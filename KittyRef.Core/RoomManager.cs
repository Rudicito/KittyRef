using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KittyRef.Core.Api;
using KittyRef.Core.Api.Models;
using KittyRef.Core.Chat;
using KittyRef.Core.Models;
using KittyRef.Core.Models.Chat;
using KittyRef.Core.Models.RoomEvents;
using KittyRef.Core.Referee;
using KittyRef.Core.Referee.Models;
using KittyRef.Core.Referee.Models.Events;
using KittyRef.Core.Referee.Models.Mapping;
using KittyRef.Core.Utils;
using Microsoft.Extensions.Logging;
using osu.NET;

namespace KittyRef.Core;

public class RoomManager : IDisposable
{
    private readonly Action<Action> post;
    private readonly ILogger<RoomManager> logger;

    public IReadOnlyDictionary<long, Room> Rooms => rooms;
    private Dictionary<long, Room> rooms;

    public IReadOnlyDictionary<long, RoomInfo> ListRoom => listRoom;
    private Dictionary<long, RoomInfo> listRoom;

    private readonly RefereeHub refereeHub;
    private readonly ChatHub chatHub;
    private readonly CachedApi cache;

    private readonly IApiRoom apiRoom;

    public RoomManager(RefereeHub refereeHub, ChatHub chatHub, OsuApiClient api, Action<Action> post, ILogger<RoomManager> logger)
    {
        this.refereeHub = refereeHub;
        this.chatHub = chatHub;
        this.post = post;
        this.logger = logger;
        cache = new CachedApi(api, null); //todo: add logger
        rooms = new Dictionary<long, Room>();
        listRoom = new Dictionary<long, RoomInfo>();

        apiRoom = new ApiRoom(api);

        addEventRouter();
    }

    public async Task OpenRoom(RoomInfo roomInfo)
    {
        var response = await refereeHub.Hub.JoinRoom(roomInfo.RoomId);

        post(() =>
        {
            var room = new Room(refereeHub.Hub, apiRoom, null, response); //todo: add logger
            rooms.Add(response.RoomId, room);

            var users = room.Players
                .Concat<User>(room.Referees)
                .Concat(room.bannedUsers)
                .ToList();

            var beatmaps = room.BeatmapQueue;

            loadUsers(room, users.Select(u => u.UserId).ToArray(), users);
            loadBeatmaps(room, beatmaps.Select(b => b.BeatmapId), beatmaps);
        });
    }

    public async Task ReloadListRoom()
    {
        var response = await refereeHub.Hub.ListRooms();

        post(() =>
        {
            listRoom = response.RoomIDs
                .Select(id => new RoomInfo { RoomId = id })
                .ToDictionary(r => r.RoomId);
        });
    }

    #region EventHandler

    private void addEventRouter()
    {
        refereeHub.Events.UserJoined += onUserJoined;
        refereeHub.Events.UserLeft += onUserLeft;
        refereeHub.Events.UserKicked += onUserKicked;
        refereeHub.Events.UserBanned += onUserBanned;
        refereeHub.Events.RefereeAdded += onRefereeAdded;
        refereeHub.Events.RefereeRemoved += onRefereeRemoved;
        refereeHub.Events.RefereeInvited += onRefereeInvited;
        refereeHub.Events.RoomSettingsChanged += onRoomSettingsChanged;
        refereeHub.Events.MatchStateChanged += onMatchStateChanged;
        refereeHub.Events.PlaylistItemAdded += onPlaylistItemAdded;
        refereeHub.Events.PlaylistItemChanged += onPlaylistItemChanged;
        refereeHub.Events.PlaylistItemRemoved += onPlaylistItemRemoved;
        refereeHub.Events.RollCompleted += onRollCompleted;
        refereeHub.Events.UserStatusChanged += onUserStatusChanged;
        refereeHub.Events.UserModsChanged += onUserModsChanged;
        refereeHub.Events.UserStyleChanged += onUserStyleChanged;
        refereeHub.Events.UserTeamChanged += onUserTeamChanged;
        refereeHub.Events.CountdownStarted += onCountdownStarted;
        refereeHub.Events.CountdownStopped += onCountdownStopped;
        refereeHub.Events.MatchStarted += onMatchStarted;
        refereeHub.Events.MatchAborted += onMatchAborted;
        refereeHub.Events.MatchCompleted += onMatchCompleted;

        chatHub.NewMessage += onNewMessage;
    }

    private void removeEventRouter()
    {
        refereeHub.Events.UserJoined -= onUserJoined;
        refereeHub.Events.UserLeft -= onUserLeft;
        refereeHub.Events.UserKicked -= onUserKicked;
        refereeHub.Events.UserBanned -= onUserBanned;
        refereeHub.Events.RefereeAdded -= onRefereeAdded;
        refereeHub.Events.RefereeRemoved -= onRefereeRemoved;
        refereeHub.Events.RefereeInvited -= onRefereeInvited;
        refereeHub.Events.RoomSettingsChanged -= onRoomSettingsChanged;
        refereeHub.Events.MatchStateChanged -= onMatchStateChanged;
        refereeHub.Events.PlaylistItemAdded -= onPlaylistItemAdded;
        refereeHub.Events.PlaylistItemChanged -= onPlaylistItemChanged;
        refereeHub.Events.PlaylistItemRemoved -= onPlaylistItemRemoved;
        refereeHub.Events.RollCompleted -= onRollCompleted;
        refereeHub.Events.UserStatusChanged -= onUserStatusChanged;
        refereeHub.Events.UserModsChanged -= onUserModsChanged;
        refereeHub.Events.UserStyleChanged -= onUserStyleChanged;
        refereeHub.Events.UserTeamChanged -= onUserTeamChanged;
        refereeHub.Events.CountdownStarted -= onCountdownStarted;
        refereeHub.Events.CountdownStopped -= onCountdownStopped;
        refereeHub.Events.MatchStarted -= onMatchStarted;
        refereeHub.Events.MatchAborted -= onMatchAborted;
        refereeHub.Events.MatchCompleted -= onMatchCompleted;

        chatHub.NewMessage -= onNewMessage;
    }

    private void onUserJoined(UserJoinedEvent e)
    {
        updateRoom(e.RoomId, room =>
        {
            var player = new Player
            {
                UserId = (int)e.UserId
            };

            room.addPlayer(player);

            var roomEvent = new RoomEvent("{0} joined the room", new UserRef((int)e.UserId));
            room.EventLog.add(roomEvent);
            loadUsers(room, [(int)e.UserId], [player], [roomEvent]);
        });
    }

    private void onUserLeft(UserLeftEvent e)
    {
        updateRoom(e.RoomId, room =>
        {
            var player = room.GetPlayer(e.UserId);
            if (player == null) return;

            room.removePlayer(player);

            var roomEvent = new RoomEvent("{0} left the room", new UserRef((int)e.UserId));
            room.EventLog.add(roomEvent);

            loadUsers(room, [(int)e.UserId], null, [roomEvent]);
        });
    }

    private void onUserKicked(UserKickedEvent e)
    {
        updateRoom(e.RoomId, room =>
        {
            var roomEvent = new RoomEvent("{0} has been kicked by {1}",
                new UserRef((int)e.KickedUserId), new UserRef((int)e.KickingUserId));

            room.EventLog.add(roomEvent);

            loadUsers(room, [(int)e.KickedUserId, (int)e.KickingUserId], null, [roomEvent]);
        });
    }

    private void onUserBanned(UserBannedEvent e)
    {
        updateRoom(e.RoomId, room =>
        {
            var user = new BannedUser
            {
                UserId = (int)e.BannedUserId,
            };

            room.addBannedUser(user);

            var roomEvent = new RoomEvent("{0} has been banned by {1}",
                new UserRef((int)e.BannedUserId), new UserRef((int)e.BanningUserId));

            room.EventLog.add(roomEvent);

            loadUsers(room, [(int)e.BannedUserId, (int)e.BanningUserId], [user], [roomEvent]);
        });
    }

    private void onRefereeAdded(RefereeAddedEvent e)
    {
        updateRoom(e.RoomId, room =>
        {
            var referee = new Models.Referee
            {
                UserId = e.UserId
            };

            room.addReferee(referee);

            var roomEvent = new RoomEvent("{0} is now a referee", new UserRef(e.UserId));
            room.EventLog.add(roomEvent);

            loadUsers(room, [e.UserId], [referee], [roomEvent]);
        });
    }

    private void onRefereeRemoved(RefereeRemovedEvent e)
    {
        updateRoom(e.RoomId, room =>
        {
            var referee = room.referees.FirstOrDefault(r => r.UserId == e.UserId);
            if (referee != null) room.removeReferee(referee);

            var roomEvent = new RoomEvent("{0} is no longer a referee", new UserRef(e.UserId));
            room.EventLog.add(roomEvent);

            loadUsers(room, [e.UserId], null, [roomEvent]);
        });
    }

    private void onRefereeInvited(RefereeInvitedEvent e)
    {
        updateRoom(e.RoomId, room =>
        {
            room.EventLog.add(
                new RoomEvent("A referee invite was sent")
            );
        });
    }

    private void onRoomSettingsChanged(RoomSettingsChangedEvent e)
    {
        updateRoom(e.RoomId, room =>
        {
            var roomEvents = new List<RoomEvent>();

            if (room.Name != e.Name)
                roomEvents.Add(new RoomEvent($"Room name changed to \"{e.Name}\""));
            if (room.Password != e.Password)
                roomEvents.Add(new RoomEvent("Room password changed"));
            if (room.Type != e.Type)
                roomEvents.Add(new RoomEvent($"Room type changed to {e.Type}"));
            if (room.QueueMode != e.QueueMode)
                roomEvents.Add(new RoomEvent($"Room queue mode changed to {e.QueueMode}"));
            if (room.MaxParticipants != e.MaxParticipants)
                roomEvents.Add(new RoomEvent($"Room max participants changed to {e.MaxParticipants}"));

            room.EventLog.add(roomEvents.ToArray());

            room.Name = e.Name;
            room.Password = e.Password;
            room.Type = e.Type;
            room.QueueMode = e.QueueMode;
            room.MaxParticipants = e.MaxParticipants;
        });
    }

    private void onMatchStateChanged(MatchStateChangedEvent e)
    {
        updateRoom(e.RoomId, room =>
        {
            var roomEvents = new List<RoomEvent>();

            if (room.Type != e.StateDto.Type)
                roomEvents.Add(new RoomEvent($"Match type changed to {e.StateDto.Type}"));
            if (room.Locked != e.StateDto.Locked)
                roomEvents.Add(new RoomEvent(e.StateDto.Locked ? "Room locked" : "Room unlocked"));

            // Slots
            var oldSlots = room.Slots;
            int?[]? newSlots = e.StateDto.Slots;

            if (oldSlots == null && newSlots != null)
                roomEvents.Add(new RoomEvent("Slots enabled"));
            else if (oldSlots != null && newSlots == null)
                roomEvents.Add(new RoomEvent("Slots disabled"));
            else if (oldSlots != null && newSlots != null && oldSlots.Count != newSlots.Length)
                roomEvents.Add(new RoomEvent($"Slots changed from {oldSlots.Count} to {newSlots.Length}"));

            room.Type = e.StateDto.Type;
            room.Locked = e.StateDto.Locked;
            var moves = room.setSlots(newSlots);

            var moveEvents = moves
                .Select(m => new RoomEvent($"{{0}} moved from slot {m.FromSlot + 1} to slot {m.ToSlot + 1}", new UserRef(m.UserId)))
                .ToList();

            roomEvents.AddRange(moveEvents);
            room.EventLog.add(roomEvents.ToArray());

            loadUsers(room, moves.Select(m => m.UserId), null, roomEvents);
        });
    }

    private void onPlaylistItemAdded(PlaylistItemAddedEvent e)
    {
        updateRoom(e.RoomId, room =>
        {
            var playlistItem = e.PlaylistItemDto.FromDto();
            room.addPlaylistItem(playlistItem);

            var roomEvent = new RoomEvent("Beatmap added in the queue : {0}",
                new BeatmapRef(e.PlaylistItemDto.BeatmapId));
            room.EventLog.add(roomEvent);

            loadBeatmaps(room, [e.PlaylistItemDto.BeatmapId], [playlistItem], [roomEvent]);
        });
    }

    private void onPlaylistItemChanged(PlaylistItemChangedEvent e)
    {
        updateRoom(e.RoomId, room =>
        {
            var dto = e.PlaylistItemDto;
            var newPi = e.PlaylistItemDto.FromDto();
            var pi = room.GetPlaylistItem(dto.PlaylistItemId);
            if (pi == null) return;

            //todo: maybe replace pi with newPi instead of changing the values, or at least reset api values (ar, od, cs...).
            // ar, od etc are currently not stored, so code is okay rn?

            pi.Ruleset = newPi.Ruleset;
            pi.BeatmapId = newPi.BeatmapId;
            pi.requiredMods = newPi.requiredMods;
            pi.allowedMods = newPi.allowedMods;
            pi.Freestyle = newPi.Freestyle;
            pi.WasPlayed = newPi.WasPlayed;
            pi.Order = newPi.Order;

            var roomEvent = new RoomEvent("Beatmap modified in the queue : {0}",
                new BeatmapRef(e.PlaylistItemDto.BeatmapId));
            room.EventLog.add(roomEvent);
            loadBeatmaps(room, [e.PlaylistItemDto.BeatmapId], [pi], [roomEvent]);
        });
    }

    private void onPlaylistItemRemoved(PlaylistItemRemovedEvent e)
    {
        updateRoom(e.RoomId, room =>
        {
            var playlistItem = room.GetPlaylistItem(e.PlaylistItemId);

            if (playlistItem != null)
            {
                room.removePlaylistItem(playlistItem);
                var roomEvent = new RoomEvent("Beatmap removed in the queue : {0}",
                    new BeatmapRef(playlistItem.BeatmapId));
                room.EventLog.add(roomEvent);
                loadBeatmaps(room, [playlistItem.BeatmapId], null, [roomEvent]);
            }
            else
            {
                // We don't have the beatmap id here
                var roomEvent = new RoomEvent("Beatmap removed in the queue");
                room.EventLog.add(roomEvent);
            }
        });
    }

    private void onRollCompleted(RollCompletedEvent e)
    {
        updateRoom(e.RoomId, room =>
        {
            room.EventLog.add(new RoomEvent($"Rolled {e.Result} points out of {e.Max}"));
        });
    }

    private void onUserStatusChanged(UserStatusChangedEvent e)
    {
        updateRoom(e.RoomId, room =>
        {
            var player = room.GetPlayer(e.UserId);

            if (player != null)
            {
                player.Status = e.Status;
                room.notifyChangedPlayer(player);
            }

            var roomEvent = new RoomEvent($"{{0}} status changed to {e.Status}", new UserRef(e.UserId));
            room.EventLog.add(roomEvent);

            loadUsers(room, [e.UserId], null, [roomEvent]);
        });
    }

    private void onUserModsChanged(UserModsChangedEvent e)
    {
        updateRoom(e.RoomId, room =>
        {
            var ruleset = room.CurrentBeatmap?.Ruleset;

            if (ruleset == null)
            {
                logger.LogWarning("User {UserId} changed their mods while the beatmap queue is empty in room {RoomId}", e.UserId, e.RoomId);
                return;
            }

            var player = room.GetPlayer(e.UserId);
            var mods = e.UserMods.Select(m => m.FromDto(ruleset.Value)).ToList();

            if (player != null)
            {
                player.UserMods = mods;
                room.notifyChangedPlayer(player);
            }

            var roomEvent = new RoomEvent($"{{0}} changed their mods to {mods.GetModsWithSettings()}",
                new UserRef(e.UserId));

            room.EventLog.add(roomEvent);

            loadUsers(room, [e.UserId], null, [roomEvent]);
        });
    }

    private void onUserStyleChanged(UserStyleChangedEvent e)
    {
        updateRoom(e.RoomId, room =>
        {
            var player = room.GetPlayer(e.UserId);
            if (player == null) return;

            Ruleset? ruleset = e.RulesetId == null ? null : RulesetMapping.ToRulesetFromInt(e.RulesetId.Value);
            int? beatmapId = e.BeatmapId;

            bool rulesetChanged = player.Ruleset != ruleset;
            bool beatmapChanged = player.BeatmapId != beatmapId;
            if (!rulesetChanged && !beatmapChanged) return;

            player.Ruleset = ruleset;
            player.BeatmapId = beatmapId;
            room.notifyChangedPlayer(player);

            bool showBeatmap = beatmapChanged && beatmapId != null;
            bool showRuleset = rulesetChanged && ruleset != null;

            RoomEvent roomEvent;

            if (beatmapId == null && ruleset == null)
            {
                roomEvent = new RoomEvent("{0} reset their style", new UserRef(e.UserId));
            }
            else if (showBeatmap && showRuleset)
            {
                roomEvent = new RoomEvent($"{{0}} changed their difficulty to {{1}} and ruleset to {ruleset!.Value}",
                    new UserRef(e.UserId), new BeatmapRef(beatmapId!.Value));
            }
            else if (showBeatmap)
            {
                roomEvent = new RoomEvent("{0} changed their difficulty to {1}",
                    new UserRef(e.UserId), new BeatmapRef(beatmapId!.Value));
            }
            else if (showRuleset)
            {
                roomEvent = new RoomEvent($"{{0}} changed their ruleset to {ruleset!.Value}",
                    new UserRef(e.UserId));
            }
            else if (rulesetChanged && ruleset == null)
            {
                roomEvent = new RoomEvent("{0} reset their ruleset",
                    new UserRef(e.UserId));
            }
            else
            {
                roomEvent = new RoomEvent("{0} reset their difficulty",
                    new UserRef(e.UserId));
            }

            room.EventLog.add(roomEvent);

            loadUsers(room, [e.UserId], null, [roomEvent]);

            if (showBeatmap)
                loadBeatmaps(room, [beatmapId!.Value], null, [roomEvent]);
        });
    }

    private void onUserTeamChanged(UserTeamChangedEvent e)
    {
        updateRoom(e.RoomId, room =>
        {
            var player = room.GetPlayer(e.UserId);
            if (player != null)
            {
                player.Team = e.Team;
                room.notifyChangedPlayer(player);
            }

            var roomEvent = new RoomEvent($"{{0}} moved to {e.Team} team",
                new UserRef(e.UserId));

            room.EventLog.add(roomEvent);

            loadUsers(room, [e.UserId], null, [roomEvent]);
        });
    }

    private void onCountdownStarted(CountdownStartedEvent e)
    {
        var now = DateTimeOffset.UtcNow;

        updateRoom(e.RoomId, room =>
        {
            switch (e.Type)
            {
                case CountdownType.MatchStart:
                    room.MatchStartCountdown = new Countdown(e.CountdownId, e.Seconds, now);
                    room.EventLog.add(new RoomEvent($"Match countdown of {e.Seconds} seconds started"));
                    break;

                case CountdownType.ServerShuttingDown:
                    room.ServerShuttingDownCountdown = new Countdown(e.CountdownId, e.Seconds, now);
                    room.EventLog.add(new RoomEvent($"Server shutting down countdown of {e.Seconds} seconds started"));
                    break;

                case CountdownType.Timer:
                    room.TimerCountdown = new Countdown(e.CountdownId, e.Seconds, now);
                    if (e.Reason != null && e.Reason.Trim() != string.Empty)
                        room.EventLog.add(new RoomEvent($"Timer countdown of {e.Seconds} seconds named \"{e.Reason}\" started"));
                    else
                        room.EventLog.add(new RoomEvent($"Timer countdown of {e.Seconds} seconds started"));
                    break;

                default:
                    logger.LogWarning("Unknown countdown type received {Type} (ID: {CountdownId}) in room {RoomId}", e.Type, e.CountdownId, e.RoomId);
                    break;
            }
        });
    }

    private void onCountdownStopped(CountdownStoppedEvent e)
    {
        updateRoom(e.RoomId, room =>
        {
            switch (e.Type)
            {
                case CountdownType.MatchStart:
                    if (room.MatchStartCountdown?.Id == e.CountdownId)
                    {
                        room.MatchStartCountdown = null;
                        room.NotifyChanged();
                    }
                    room.EventLog.add(new RoomEvent("Match countdown aborted"));
                    break;

                case CountdownType.ServerShuttingDown:
                    if (room.ServerShuttingDownCountdown?.Id == e.CountdownId)
                    {
                        room.ServerShuttingDownCountdown = null;
                        room.NotifyChanged();
                    }
                    room.EventLog.add(new RoomEvent("Server shutting down countdown aborted"));
                    break;

                case CountdownType.Timer:
                    if (room.TimerCountdown?.Id == e.CountdownId)
                    {
                        room.TimerCountdown = null;
                        room.NotifyChanged();
                    }
                    room.EventLog.add(new RoomEvent("Timer countdown aborted"));
                    break;

                default:
                    logger.LogWarning("Unknown countdown type received {Type} (ID: {CountdownId}) in room {RoomId}", e.Type, e.CountdownId, e.RoomId);
                    break;
            }
        }, false);
    }

    private void onMatchStarted(MatchStartedEvent e)
    {
        updateRoom(e.RoomId, room =>
        {
            room.EventLog.add(new RoomEvent("Match started"));
        });
    }

    private void onMatchAborted(MatchAbortedEvent e)
    {
        updateRoom(e.RoomId, room =>
        {
            room.EventLog.add(new RoomEvent("Match aborted"));
        });
    }

    private void onMatchCompleted(MatchCompletedEvent e)
    {
        updateRoom(e.RoomId, room =>
        {
            room.EventLog.add(new RoomEvent("Match completed"));
        });
    }

    private void updateRoom(long roomId, Action<Room> change, bool triggerChanged = true)
    {
        post(() =>
        {
            if (disposed)
                return;

            if (!rooms.TryGetValue(roomId, out var room) || room.Lifetime.IsCancellationRequested)
                return;

            internalUpdateRoom(room, change, triggerChanged);
        });
    }

    private void updateRoom(Room room, Action<Room> change, bool triggerChanged = true)
    {
        post(() =>
        {
            if (disposed)
                return;

            if (room.Lifetime.IsCancellationRequested)
                return;

            internalUpdateRoom(room, change, triggerChanged);
        });
    }

    private void internalUpdateRoom(Room room, Action<Room> change, bool triggerChanged = true)
    {
        try
        {
            change(room);

            if (triggerChanged) room.NotifyChanged();
        }
        catch (Exception e)
        {
            logger.LogError(e, "Failed to update the room {RoomId}", room.RoomId);
        }
    }

    private void onNewMessage(ChatNewMessage e)
    {
        try
        {
            foreach (var group in e.Messages.GroupBy(m => m.ChannelId))
            {
                var messages = group.Select(m => new Message
                {
                    Id = m.MessageId,
                    Uuid = m.UUID ?? string.Empty,
                    UserId = m.SenderId,
                    Username = m.Sender?.Username,
                    Content = m.Content,
                    Timestamp = m.Timestamp
                }).ToList();

                long channelId = group.Key;

                post(() =>
                {
                    if (disposed) return;

                    var room = rooms.Values.FirstOrDefault(r => r.chatChannelId == channelId);
                    if (room == null) return;

                    internalUpdateRoom(room, r =>
                    {
                        r.addMessages(messages.ToArray());
                    });
                });
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to process a chat message event");
        }
    }

    #endregion

    #region Data loading

    private void loadUsers(
        Room room,
        IEnumerable<int> ids,
        IReadOnlyCollection<User>? users = null,
        IReadOnlyCollection<RoomEvent>? events = null)
    {
        int[] distinctIds = ids.Distinct().ToArray();
        if (distinctIds.Length == 0 || (users == null && events == null))
            return;

        runSafely(room, "load users", async () =>
        {
            var dtos = await cache.GetUsers(distinctIds, room.Lifetime);

            updateRoom(room, _ =>
            {
                if (users != null)
                {
                    foreach (var user in users)
                    {
                        if (dtos.TryGetValue(user.UserId, out var dto))
                        {
                            populateUser(user, dto);
                            triggerUserChange(user, room);
                        }
                    }
                }

                if (events != null)
                {
                    foreach (var roomEvent in events)
                    foreach (int id in roomEvent.UserIds)
                    {
                        if (dtos.TryGetValue(id, out var dto))
                            room.EventLog.resolveUser(roomEvent, id, dto.Username);
                    }
                }
            });
        });
    }

    private void loadBeatmaps(
        Room room,
        IEnumerable<int> ids,
        IReadOnlyCollection<PlaylistItem>? beatmaps = null,
        IReadOnlyCollection<RoomEvent>? events = null)
    {
        int[] distinctIds = ids.Distinct().ToArray();
        if (distinctIds.Length == 0 || (beatmaps == null && events == null))
            return;

        runSafely(room, "load beatmaps", async () =>
        {
            var dtos = await cache.GetBeatmaps(distinctIds, room.Lifetime);

            updateRoom(room, _ =>
            {
                if (beatmaps != null)
                    foreach (var beatmap in beatmaps)
                    {
                        if (dtos.TryGetValue(beatmap.BeatmapId, out var dto))
                        {
                            populateBeatmap(beatmap, dto);
                            room.notifyChangedPlaylistItem(beatmap);
                        }
                    }

                if (events != null)
                    foreach (var roomEvent in events)
                    foreach (int id in roomEvent.BeatmapIds)
                    {
                        if (dtos.TryGetValue(id, out var dto))
                            room.EventLog.resolveBeatmap(roomEvent, id, dto.Title);
                    }
            });
        });
    }

    private void runSafely(Room room, string what, Func<Task> work)
    {
        _ = run();
        return;

        async Task run()
        {
            try
            {
                await work();
            }
            catch (OperationCanceledException) when (room.Lifetime.IsCancellationRequested) { }
            catch (Exception e)
            {
                logger.LogError(e, "Failed to {What} for room {RoomId}", what, room.RoomId);
            }
        }
    }

    private void populateUser(User user, UserDto dto)
    {
        user.Username = dto.Username;
    }

    private void populateBeatmap(PlaylistItem beatmap, BeatmapDto dto)
    {
        beatmap.Title = dto.Title;
        beatmap.OriginalRuleset = dto.OriginalRuleset;
    }

    private void triggerUserChange(User user, Room room)
    {
        switch (user)
        {
            case Player p:
                room.notifyChangedPlayer(p);
                break;

            case Models.Referee r:
                room.notifyChangedReferee(r);
                break;
        }
    }

#endregion

    private volatile bool disposed;

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;

        foreach (var room in rooms)
            room.Value.Dispose();

        removeEventRouter();

        cache.Dispose();

        GC.SuppressFinalize(this);
    }
}
