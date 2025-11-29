namespace eCommerce.UsersService.Application.DTOs;

public record SyncUserResultDTO(
    UserDTO User,
    SyncResultStatus Status);

public enum SyncResultStatus
{
    Created,
    Updated,
    Unchanged 
}
