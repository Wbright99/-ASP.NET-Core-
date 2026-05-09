namespace SmartCommunity.Core.DTOs
{
    public class ElderlyProfileDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public string? Phone { get; set; }
        public string IdCard { get; set; } = string.Empty;
        public DateTime Birthday { get; set; }
        public string Gender { get; set; } = "男";
        public string Address { get; set; } = string.Empty;
        public string? MedicalHistory { get; set; }
        public string? AllergyInfo { get; set; }
        public string? EmergencyContact { get; set; }
        public string? EmergencyPhone { get; set; }
        public string? Photo { get; set; }
        public string? InviteCode { get; set; }
    }

    public class ElderlyProfileCreateDto
    {
        public int UserId { get; set; }
        public string IdCard { get; set; } = string.Empty;
        public DateTime Birthday { get; set; }
        public string Gender { get; set; } = "男";
        public string Address { get; set; } = string.Empty;
        public string? MedicalHistory { get; set; }
        public string? AllergyInfo { get; set; }
        public string? EmergencyContact { get; set; }
        public string? EmergencyPhone { get; set; }
    }

    public class FamilyRelationDto
    {
        public int Id { get; set; }
        public int FamilyUserId { get; set; }
        public string? FamilyUserName { get; set; }
        public int ElderlyUserId { get; set; }
        public string? ElderlyUserName { get; set; }
        public string Relation { get; set; } = string.Empty;
    }

    public class FamilyRelationCreateDto
    {
        public int FamilyUserId { get; set; }
        public int ElderlyUserId { get; set; }
        public string Relation { get; set; } = string.Empty;
    }

    public class BindByInviteCodeDto
    {
        public string InviteCode { get; set; } = string.Empty;
        public string Relation { get; set; } = string.Empty;
    }
}
