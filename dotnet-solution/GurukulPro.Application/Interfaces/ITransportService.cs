using GurukulPro.Application.Common;
using GurukulPro.Application.DTOs;

namespace GurukulPro.Application.Interfaces;

public interface ITransportService
{
    Task<IEnumerable<BusRouteDto>> GetRoutesAsync(Guid schoolId);
    Task<BusRouteDto?> GetRouteByIdAsync(Guid id);
    Task<ServiceResult<BusRouteDto>> CreateRouteAsync(Guid schoolId, CreateBusRouteDto dto);
    Task<ServiceResult<BusRouteDto>> UpdateRouteAsync(Guid id, CreateBusRouteDto dto);
    Task<ServiceResult<bool>> DeleteRouteAsync(Guid id);

    Task<IEnumerable<VehicleDto>> GetVehiclesAsync(Guid schoolId);
    Task<ServiceResult<VehicleDto>> CreateVehicleAsync(Guid schoolId, CreateVehicleDto dto);
    Task<ServiceResult<VehicleDto>> UpdateVehicleAsync(Guid id, CreateVehicleDto dto);
    Task<ServiceResult<bool>> DeleteVehicleAsync(Guid id);
}
