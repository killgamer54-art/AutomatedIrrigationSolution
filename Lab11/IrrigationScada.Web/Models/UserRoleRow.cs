namespace IrrigationScada.Web.Models;

// ЛР №11: рядок таблиці сторінки Users (у кожного користувача одна роль)
public class UserRoleRow
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}
