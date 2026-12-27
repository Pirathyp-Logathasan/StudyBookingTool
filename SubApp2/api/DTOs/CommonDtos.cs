namespace StudyBookingTool.DTOs;

// Mirrors vite/SubApp2/src/types.ts. JSON is camelCase, so "Token" is sent as "token".

/// Error body for every failed request: { reason: "..." }
public record ApiError(string Reason);

/// Requests that need a logged in user send the token in the body.
public class AuthRequest
{
  public string Token { get; set; } = string.Empty;
}

/// Shared by the delete endpoints: { token, id }
public class IdRequest : AuthRequest
{
  public string Id { get; set; } = string.Empty;
}

/// POST /api/room/query and /api/attribute/query
public class QueryRequest
{
  public string? Query { get; set; }
}
