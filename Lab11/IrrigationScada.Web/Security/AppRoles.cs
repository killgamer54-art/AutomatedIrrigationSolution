namespace IrrigationScada.Web.Security;

// ЛР №11: назви ролей в одному місці.
// «Користувач» = Operator, «налагоджувач» = Technician, «адміністратор» = Admin
public static class AppRoles
{
    public const string Admin = "Admin";
    public const string Operator = "Operator";
    public const string Technician = "Technician";
}
