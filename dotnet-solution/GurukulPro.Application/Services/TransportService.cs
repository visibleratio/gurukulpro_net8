using AutoMapper;
using GurukulPro.Application.Common;
using GurukulPro.Application.DTOs;
using GurukulPro.Application.Interfaces;
using GurukulPro.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace GurukulPro.Application.Services;

public class TransportService : ITransportService
{
    private readonly IRepository<BusRoute> _routeRepo;
    private readonly IRepository<Vehicle> _vehicleRepo;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly ILogger<TransportService> _logger;

    public TransportService(
        IRepository<BusRoute> routeRepo,
        IRepository<Vehicle> vehicleRepo,
        IUnitOfWork uow,
        IMapper mapper,
        ILogger<TransportService> logger)
    {
        _routeRepo = routeRepo;
        _vehicleRepo = vehicleRepo;
        _uow = uow;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IEnumerable<BusRouteDto>> GetRoutesAsync(Guid schoolId)
    {
        var items = await _routeRepo.FindAsync(r => r.SchoolId == schoolId);
        return _mapper.Map<IEnumerable<BusRouteDto>>(items);
    }

    public async Task<BusRouteDto?> GetRouteByIdAsync(Guid id)
    {
        var route = await _routeRepo.GetByIdAsync(id);
        return route is null ? null : _mapper.Map<BusRouteDto>(route);
    }

    public async Task<ServiceResult<BusRouteDto>> CreateRouteAsync(Guid schoolId, CreateBusRouteDto dto)
    {
        try
        {
            var route = _mapper.Map<BusRoute>(dto);
            route.SchoolId = schoolId;
            await _routeRepo.AddAsync(route);
            await _uow.SaveChangesAsync();
            return ServiceResult<BusRouteDto>.Ok(_mapper.Map<BusRouteDto>(route));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating route");
            return ServiceResult<BusRouteDto>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<BusRouteDto>> UpdateRouteAsync(Guid id, CreateBusRouteDto dto)
    {
        try
        {
            var route = await _routeRepo.GetByIdAsync(id);
            if (route is null) return ServiceResult<BusRouteDto>.Fail("Route not found");
            _mapper.Map(dto, route);
            route.UpdatedAt = DateTime.UtcNow;
            await _routeRepo.UpdateAsync(route);
            await _uow.SaveChangesAsync();
            return ServiceResult<BusRouteDto>.Ok(_mapper.Map<BusRouteDto>(route));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating route {Id}", id);
            return ServiceResult<BusRouteDto>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<bool>> DeleteRouteAsync(Guid id)
    {
        try
        {
            var route = await _routeRepo.GetByIdAsync(id);
            if (route is null) return ServiceResult<bool>.Fail("Route not found");
            await _routeRepo.DeleteAsync(route);
            await _uow.SaveChangesAsync();
            return ServiceResult<bool>.Ok(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting route {Id}", id);
            return ServiceResult<bool>.Fail(ex.Message);
        }
    }

    public async Task<IEnumerable<VehicleDto>> GetVehiclesAsync(Guid schoolId)
    {
        var items = await _vehicleRepo.FindAsync(v => v.SchoolId == schoolId);
        return _mapper.Map<IEnumerable<VehicleDto>>(items);
    }

    public async Task<ServiceResult<VehicleDto>> CreateVehicleAsync(Guid schoolId, CreateVehicleDto dto)
    {
        try
        {
            var vehicle = _mapper.Map<Vehicle>(dto);
            vehicle.SchoolId = schoolId;
            await _vehicleRepo.AddAsync(vehicle);
            await _uow.SaveChangesAsync();
            return ServiceResult<VehicleDto>.Ok(_mapper.Map<VehicleDto>(vehicle));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating vehicle");
            return ServiceResult<VehicleDto>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<VehicleDto>> UpdateVehicleAsync(Guid id, CreateVehicleDto dto)
    {
        try
        {
            var vehicle = await _vehicleRepo.GetByIdAsync(id);
            if (vehicle is null) return ServiceResult<VehicleDto>.Fail("Vehicle not found");
            _mapper.Map(dto, vehicle);
            await _vehicleRepo.UpdateAsync(vehicle);
            await _uow.SaveChangesAsync();
            return ServiceResult<VehicleDto>.Ok(_mapper.Map<VehicleDto>(vehicle));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating vehicle {Id}", id);
            return ServiceResult<VehicleDto>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<bool>> DeleteVehicleAsync(Guid id)
    {
        try
        {
            var vehicle = await _vehicleRepo.GetByIdAsync(id);
            if (vehicle is null) return ServiceResult<bool>.Fail("Vehicle not found");
            await _vehicleRepo.DeleteAsync(vehicle);
            await _uow.SaveChangesAsync();
            return ServiceResult<bool>.Ok(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting vehicle {Id}", id);
            return ServiceResult<bool>.Fail(ex.Message);
        }
    }
}
