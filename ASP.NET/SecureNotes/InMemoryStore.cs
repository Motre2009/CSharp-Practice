namespace SecureNotes;

public sealed class InMemoryStore
{
    private readonly object _sync = new();
    private readonly Dictionary<string, UserAccount> _usersByName = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, UserAccount> _usersById = new(StringComparer.Ordinal);
    private readonly Dictionary<long, Note> _notes = new();
    private readonly Dictionary<string, RefreshSession> _refreshSessions = new(StringComparer.Ordinal);
    private long _nextNoteId;

    public InMemoryStore()
    {
        AddUser(new UserAccount(
            "1",
            "alice",
            "AQAAAAIAAYagAAAAEJSVV/J3XdtNwHzLXoFbzG5/LGTMBZ0kl/UBHlkwX0JZwMiiqs29qRI5+uPmHJBXCg=="));

        AddUser(new UserAccount(
            "2",
            "bob",
            "AQAAAAIAAYagAAAAELs0/1qSt1ujgY8OIoz/51UfDs7AWyBslQbKqCIN37PxvvKF691RBahZAURTajF9cQ=="));
    }

    public UserAccount? FindUser(string username)
    {
        lock (_sync)
        {
            return _usersByName.GetValueOrDefault(username);
        }
    }

    public UserAccount? FindUserById(string userId)
    {
        lock (_sync)
        {
            return _usersById.GetValueOrDefault(userId);
        }
    }

    public Note CreateNote(string ownerId, string title, string content, DateTime nowUtc)
    {
        lock (_sync)
        {
            var id = ++_nextNoteId;
            var note = new Note(id, title, content, ownerId, nowUtc, nowUtc);
            _notes.Add(id, note);
            return note;
        }
    }

    public IReadOnlyList<Note> GetNotes(string ownerId)
    {
        lock (_sync)
        {
            return _notes.Values
                .Where(note => note.OwnerId == ownerId)
                .OrderBy(note => note.Id)
                .ToList();
        }
    }

    public Note? GetNote(long id)
    {
        lock (_sync)
        {
            return _notes.GetValueOrDefault(id);
        }
    }

    public NoteOperationResult UpdateNote(
        long id,
        string ownerId,
        string title,
        string content,
        DateTime nowUtc,
        out Note? updatedNote)
    {
        lock (_sync)
        {
            updatedNote = null;

            if (!_notes.TryGetValue(id, out var existing))
            {
                return NoteOperationResult.NotFound;
            }

            if (existing.OwnerId != ownerId)
            {
                return NoteOperationResult.Forbidden;
            }

            updatedNote = existing with
            {
                Title = title,
                Content = content,
                UpdatedAt = nowUtc
            };

            _notes[id] = updatedNote;
            return NoteOperationResult.Success;
        }
    }

    public NoteOperationResult DeleteNote(long id, string ownerId)
    {
        lock (_sync)
        {
            if (!_notes.TryGetValue(id, out var existing))
            {
                return NoteOperationResult.NotFound;
            }

            if (existing.OwnerId != ownerId)
            {
                return NoteOperationResult.Forbidden;
            }

            _notes.Remove(id);
            return NoteOperationResult.Success;
        }
    }

    public void AddRefreshSession(string tokenHash, string userId, DateTime expiresAtUtc, DateTime nowUtc)
    {
        lock (_sync)
        {
            var expiredKeys = _refreshSessions
                .Where(pair => pair.Value.ExpiresAtUtc <= nowUtc)
                .Select(pair => pair.Key)
                .ToList();

            foreach (var key in expiredKeys)
            {
                _refreshSessions.Remove(key);
            }

            _refreshSessions[tokenHash] = new RefreshSession(userId, expiresAtUtc);
        }
    }

    public RefreshSession? ConsumeRefreshSession(string tokenHash, DateTime nowUtc)
    {
        lock (_sync)
        {
            if (!_refreshSessions.Remove(tokenHash, out var session))
            {
                return null;
            }

            return session.ExpiresAtUtc <= nowUtc ? null : session;
        }
    }

    private void AddUser(UserAccount user)
    {
        _usersByName.Add(user.Username, user);
        _usersById.Add(user.Id, user);
    }
}
