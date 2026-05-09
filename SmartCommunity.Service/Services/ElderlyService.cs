using Microsoft.EntityFrameworkCore;
using SmartCommunity.Core.DTOs;
using SmartCommunity.Core.Entities;
using SmartCommunity.Core.Enums;
using SmartCommunity.Core.Interfaces;

namespace SmartCommunity.Service.Services
{
    public class ElderlyService : IElderlyService
    {
        private readonly IUnitOfWork _uow;

        public ElderlyService(IUnitOfWork uow) => _uow = uow;

        public async Task<ApiResponse<ElderlyProfileDto>> GetByIdAsync(int id)
        {
            var profile = await _uow.ElderlyProfiles.Query()
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (profile == null) return ApiResponse<ElderlyProfileDto>.Fail("老人档案不存在");
            return ApiResponse<ElderlyProfileDto>.Success(MapToDto(profile));
        }

        public async Task<ApiResponse<ElderlyProfileDto>> GetByUserIdAsync(int userId)
        {
            var profile = await _uow.ElderlyProfiles.Query()
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.UserId == userId);

            if (profile == null) return ApiResponse<ElderlyProfileDto>.Fail("老人档案不存在");
            return ApiResponse<ElderlyProfileDto>.Success(MapToDto(profile));
        }

        public async Task<ApiResponse<List<ElderlyProfileDto>>> GetAllAsync()
        {
            var profiles = await _uow.ElderlyProfiles.Query()
                .Include(e => e.User)
                .Select(e => MapToDto(e))
                .ToListAsync();

            return ApiResponse<List<ElderlyProfileDto>>.Success(profiles);
        }

        public async Task<ApiResponse<ElderlyProfileDto>> CreateAsync(ElderlyProfileCreateDto dto)
        {
            if (await _uow.ElderlyProfiles.ExistsAsync(e => e.UserId == dto.UserId))
                return ApiResponse<ElderlyProfileDto>.Fail("该用户已存在老人档案");

            var profile = new ElderlyProfile
            {
                UserId = dto.UserId,
                IdCard = dto.IdCard,
                Birthday = dto.Birthday,
                Gender = dto.Gender,
                Address = dto.Address,
                MedicalHistory = dto.MedicalHistory,
                AllergyInfo = dto.AllergyInfo,
                EmergencyContact = dto.EmergencyContact,
                EmergencyPhone = dto.EmergencyPhone,
                InviteCode = GenerateCode(),
                CreatedAt = DateTime.Now
            };

            await _uow.ElderlyProfiles.AddAsync(profile);
            await _uow.SaveChangesAsync();

            var result = await _uow.ElderlyProfiles.Query().Include(e => e.User).FirstAsync(e => e.Id == profile.Id);
            return ApiResponse<ElderlyProfileDto>.Success(MapToDto(result), "创建成功");
        }

        public async Task<ApiResponse<ElderlyProfileDto>> UpdateAsync(int id, ElderlyProfileCreateDto dto)
        {
            var profile = await _uow.ElderlyProfiles.GetByIdAsync(id);
            if (profile == null) return ApiResponse<ElderlyProfileDto>.Fail("老人档案不存在");

            profile.IdCard = dto.IdCard;
            profile.Birthday = dto.Birthday;
            profile.Gender = dto.Gender;
            profile.Address = dto.Address;
            profile.MedicalHistory = dto.MedicalHistory;
            profile.AllergyInfo = dto.AllergyInfo;
            profile.EmergencyContact = dto.EmergencyContact;
            profile.EmergencyPhone = dto.EmergencyPhone;

            _uow.ElderlyProfiles.Update(profile);
            await _uow.SaveChangesAsync();

            var result = await _uow.ElderlyProfiles.Query().Include(e => e.User).FirstAsync(e => e.Id == id);
            return ApiResponse<ElderlyProfileDto>.Success(MapToDto(result), "更新成功");
        }

        public async Task<ApiResponse<FamilyRelationDto>> AddFamilyRelationAsync(FamilyRelationCreateDto dto)
        {
            if (await _uow.FamilyRelations.ExistsAsync(f => f.FamilyUserId == dto.FamilyUserId && f.ElderlyUserId == dto.ElderlyUserId))
                return ApiResponse<FamilyRelationDto>.Fail("已绑定该老人");

            var relation = new FamilyRelation
            {
                FamilyUserId = dto.FamilyUserId,
                ElderlyUserId = dto.ElderlyUserId,
                Relation = dto.Relation,
                CreatedAt = DateTime.Now
            };

            await _uow.FamilyRelations.AddAsync(relation);
            await _uow.SaveChangesAsync();

            var result = await _uow.FamilyRelations.Query()
                .Include(f => f.FamilyUser).Include(f => f.ElderlyUser)
                .FirstAsync(f => f.Id == relation.Id);

            return ApiResponse<FamilyRelationDto>.Success(MapRelationToDto(result), "绑定成功");
        }

        public async Task<ApiResponse<List<FamilyRelationDto>>> GetFamilyRelationsAsync(int elderlyUserId)
        {
            var list = await _uow.FamilyRelations.Query()
                .Include(f => f.FamilyUser).Include(f => f.ElderlyUser)
                .Where(f => f.ElderlyUserId == elderlyUserId)
                .Select(f => MapRelationToDto(f))
                .ToListAsync();

            return ApiResponse<List<FamilyRelationDto>>.Success(list);
        }

        public async Task<ApiResponse<List<ElderlyProfileDto>>> GetElderlyByFamilyAsync(int familyUserId)
        {
            var elderlyUserIds = await _uow.FamilyRelations.Query()
                .Where(f => f.FamilyUserId == familyUserId)
                .Select(f => f.ElderlyUserId)
                .ToListAsync();

            var profiles = await _uow.ElderlyProfiles.Query()
                .Include(e => e.User)
                .Where(e => elderlyUserIds.Contains(e.UserId))
                .Select(e => MapToDto(e))
                .ToListAsync();

            return ApiResponse<List<ElderlyProfileDto>>.Success(profiles);
        }

        public async Task<ApiResponse<string>> GenerateInviteCodeAsync(int elderlyUserId)
        {
            var profile = await _uow.ElderlyProfiles.FirstOrDefaultAsync(e => e.UserId == elderlyUserId);
            if (profile == null) return ApiResponse<string>.Fail("老人档案不存在");

            profile.InviteCode = GenerateCode();
            _uow.ElderlyProfiles.Update(profile);
            await _uow.SaveChangesAsync();

            return ApiResponse<string>.Success(profile.InviteCode, "邀请码已生成");
        }

        public async Task<ApiResponse<ElderlyProfileDto>> BindByInviteCodeAsync(int familyUserId, string inviteCode)
        {
            if (string.IsNullOrWhiteSpace(inviteCode))
                return ApiResponse<ElderlyProfileDto>.Fail("请输入邀请码");

            var profile = await _uow.ElderlyProfiles.Query()
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.InviteCode == inviteCode.Trim().ToUpper());

            if (profile == null)
                return ApiResponse<ElderlyProfileDto>.Fail("邀请码无效，请检查后重试");

            if (profile.UserId == familyUserId)
                return ApiResponse<ElderlyProfileDto>.Fail("不能绑定自己");

            // 自动创建绑定关系
            if (!await _uow.FamilyRelations.ExistsAsync(f => f.FamilyUserId == familyUserId && f.ElderlyUserId == profile.UserId))
            {
                await _uow.FamilyRelations.AddAsync(new FamilyRelation
                {
                    FamilyUserId = familyUserId,
                    ElderlyUserId = profile.UserId,
                    Relation = "家属",
                    CreatedAt = DateTime.Now
                });
                await _uow.SaveChangesAsync();
            }

            return ApiResponse<ElderlyProfileDto>.Success(MapToDto(profile), "绑定成功");
        }

        private static readonly Random _random = new();

        private static string GenerateCode()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            lock (_random)
            {
                return new string(Enumerable.Range(0, 6).Select(_ => chars[_random.Next(chars.Length)]).ToArray());
            }
        }

        private static ElderlyProfileDto MapToDto(ElderlyProfile e) => new()
        {
            Id = e.Id,
            UserId = e.UserId,
            UserName = e.User?.RealName,
            Phone = e.User?.Phone,
            IdCard = e.IdCard,
            Birthday = e.Birthday,
            Gender = e.Gender,
            Address = e.Address,
            MedicalHistory = e.MedicalHistory,
            AllergyInfo = e.AllergyInfo,
            EmergencyContact = e.EmergencyContact,
            EmergencyPhone = e.EmergencyPhone,
            Photo = e.Photo,
            InviteCode = e.InviteCode
        };

        private static FamilyRelationDto MapRelationToDto(FamilyRelation f) => new()
        {
            Id = f.Id,
            FamilyUserId = f.FamilyUserId,
            FamilyUserName = f.FamilyUser?.RealName,
            ElderlyUserId = f.ElderlyUserId,
            ElderlyUserName = f.ElderlyUser?.RealName,
            Relation = f.Relation
        };
    }
}
