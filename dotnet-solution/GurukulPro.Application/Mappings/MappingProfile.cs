using AutoMapper;
using GurukulPro.Application.DTOs;
using GurukulPro.Domain.Entities;
using System.Text.Json;

namespace GurukulPro.Application.Mappings;

public class GurukulProMappingProfile : AutoMapper.Profile
{
    public GurukulProMappingProfile()
    {
        CreateMap<Student, StudentDto>();
        CreateMap<CreateStudentDto, Student>();
        CreateMap<UpdateStudentDto, Student>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        CreateMap<Staff, StaffDto>();
        CreateMap<CreateStaffDto, Staff>();
        CreateMap<UpdateStaffDto, Staff>();

        CreateMap<Notice, NoticeDto>()
            .ForMember(d => d.DeliveryChannels, opt => opt.MapFrom(s =>
                string.IsNullOrEmpty(s.DeliveryChannelsJson) ? Array.Empty<string>()
                : JsonSerializer.Deserialize<string[]>(s.DeliveryChannelsJson, (JsonSerializerOptions?)null) ?? Array.Empty<string>()));
        CreateMap<CreateNoticeDto, Notice>()
            .ForMember(d => d.DeliveryChannelsJson, opt => opt.MapFrom(s =>
                JsonSerializer.Serialize(s.DeliveryChannels, (JsonSerializerOptions?)null)));

        CreateMap<FeeType, FeeTypeDto>();
        CreateMap<CreateFeeTypeDto, FeeType>();
        CreateMap<FeeRecord, FeeRecordDto>()
            .ForMember(d => d.StudentName, opt => opt.MapFrom(s => s.Student != null ? $"{s.Student.FirstName} {s.Student.LastName}" : string.Empty))
            .ForMember(d => d.FeeTypeName, opt => opt.MapFrom(s => s.FeeType != null ? s.FeeType.Name : string.Empty));
        CreateMap<CreateFeeRecordDto, FeeRecord>();
        CreateMap<Expense, ExpenseDto>();
        CreateMap<CreateExpenseDto, Expense>();

        CreateMap<BusRoute, BusRouteDto>();
        CreateMap<CreateBusRouteDto, BusRoute>();
        CreateMap<RouteStop, RouteStopDto>();

        CreateMap<Vehicle, VehicleDto>();
        CreateMap<CreateVehicleDto, Vehicle>();

        CreateMap<AgendaEvent, AgendaEventDto>()
            .ForMember(d => d.Participants, opt => opt.MapFrom(s =>
                string.IsNullOrEmpty(s.ParticipantsJson) ? Array.Empty<string>()
                : JsonSerializer.Deserialize<string[]>(s.ParticipantsJson, (JsonSerializerOptions?)null) ?? Array.Empty<string>()));
        CreateMap<CreateAgendaEventDto, AgendaEvent>()
            .ForMember(d => d.ParticipantsJson, opt => opt.MapFrom(s =>
                JsonSerializer.Serialize(s.Participants, (JsonSerializerOptions?)null)));

        CreateMap<Admission, AdmissionDto>();
        CreateMap<CreateAdmissionDto, Admission>();
        CreateMap<UpdateAdmissionDto, Admission>();
    }
}
