using AutoMapper;
using GurukulPro.Application.Common;
using GurukulPro.Application.DTOs;
using GurukulPro.Application.Interfaces;
using GurukulPro.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace GurukulPro.Application.Services;

public class FinanceService : IFinanceService
{
    private readonly IRepository<FeeType> _feeTypeRepo;
    private readonly IRepository<FeeRecord> _feeRecordRepo;
    private readonly IRepository<Expense> _expenseRepo;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly ILogger<FinanceService> _logger;

    public FinanceService(
        IRepository<FeeType> feeTypeRepo,
        IRepository<FeeRecord> feeRecordRepo,
        IRepository<Expense> expenseRepo,
        IUnitOfWork uow,
        IMapper mapper,
        ILogger<FinanceService> logger)
    {
        _feeTypeRepo = feeTypeRepo;
        _feeRecordRepo = feeRecordRepo;
        _expenseRepo = expenseRepo;
        _uow = uow;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IEnumerable<FeeTypeDto>> GetFeeTypesAsync(Guid schoolId)
    {
        var items = await _feeTypeRepo.FindAsync(f => f.SchoolId == schoolId);
        return _mapper.Map<IEnumerable<FeeTypeDto>>(items);
    }

    public async Task<ServiceResult<FeeTypeDto>> CreateFeeTypeAsync(Guid schoolId, CreateFeeTypeDto dto)
    {
        try
        {
            var feeType = _mapper.Map<FeeType>(dto);
            feeType.SchoolId = schoolId;
            await _feeTypeRepo.AddAsync(feeType);
            await _uow.SaveChangesAsync();
            return ServiceResult<FeeTypeDto>.Ok(_mapper.Map<FeeTypeDto>(feeType));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating fee type");
            return ServiceResult<FeeTypeDto>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<FeeTypeDto>> UpdateFeeTypeAsync(Guid id, CreateFeeTypeDto dto)
    {
        try
        {
            var feeType = await _feeTypeRepo.GetByIdAsync(id);
            if (feeType is null) return ServiceResult<FeeTypeDto>.Fail("Fee type not found");
            _mapper.Map(dto, feeType);
            await _feeTypeRepo.UpdateAsync(feeType);
            await _uow.SaveChangesAsync();
            return ServiceResult<FeeTypeDto>.Ok(_mapper.Map<FeeTypeDto>(feeType));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating fee type {Id}", id);
            return ServiceResult<FeeTypeDto>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<bool>> DeleteFeeTypeAsync(Guid id)
    {
        try
        {
            var feeType = await _feeTypeRepo.GetByIdAsync(id);
            if (feeType is null) return ServiceResult<bool>.Fail("Fee type not found");
            await _feeTypeRepo.DeleteAsync(feeType);
            await _uow.SaveChangesAsync();
            return ServiceResult<bool>.Ok(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting fee type {Id}", id);
            return ServiceResult<bool>.Fail(ex.Message);
        }
    }

    public async Task<PagedResult<FeeRecordDto>> GetFeeRecordsAsync(Guid schoolId, int page, int pageSize, Guid? studentId = null)
    {
        var (items, total) = await _feeRecordRepo.GetPagedAsync(
            r => r.SchoolId == schoolId && (studentId == null || r.StudentId == studentId),
            page, pageSize);

        return new PagedResult<FeeRecordDto>
        {
            Items = _mapper.Map<IEnumerable<FeeRecordDto>>(items),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<ServiceResult<FeeRecordDto>> CreateFeeRecordAsync(Guid schoolId, CreateFeeRecordDto dto)
    {
        try
        {
            var record = _mapper.Map<FeeRecord>(dto);
            record.SchoolId = schoolId;
            await _feeRecordRepo.AddAsync(record);
            await _uow.SaveChangesAsync();
            return ServiceResult<FeeRecordDto>.Ok(_mapper.Map<FeeRecordDto>(record));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating fee record");
            return ServiceResult<FeeRecordDto>.Fail(ex.Message);
        }
    }

    public async Task<PagedResult<ExpenseDto>> GetExpensesAsync(Guid schoolId, int page, int pageSize)
    {
        var (items, total) = await _expenseRepo.GetPagedAsync(e => e.SchoolId == schoolId, page, pageSize);
        return new PagedResult<ExpenseDto>
        {
            Items = _mapper.Map<IEnumerable<ExpenseDto>>(items),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<ServiceResult<ExpenseDto>> CreateExpenseAsync(Guid schoolId, CreateExpenseDto dto)
    {
        try
        {
            var expense = _mapper.Map<Expense>(dto);
            expense.SchoolId = schoolId;
            await _expenseRepo.AddAsync(expense);
            await _uow.SaveChangesAsync();
            return ServiceResult<ExpenseDto>.Ok(_mapper.Map<ExpenseDto>(expense));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating expense");
            return ServiceResult<ExpenseDto>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<bool>> DeleteExpenseAsync(Guid id)
    {
        try
        {
            var expense = await _expenseRepo.GetByIdAsync(id);
            if (expense is null) return ServiceResult<bool>.Fail("Expense not found");
            await _expenseRepo.DeleteAsync(expense);
            await _uow.SaveChangesAsync();
            return ServiceResult<bool>.Ok(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting expense {Id}", id);
            return ServiceResult<bool>.Fail(ex.Message);
        }
    }
}
