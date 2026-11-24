namespace aparatura.entity.Dto;

public sealed record ChangePasswordDto(string currentPassword, string newPassword, string confirmNewPassword);
