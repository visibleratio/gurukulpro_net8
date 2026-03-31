using GurukulPro.Application.Common;
using GurukulPro.Application.DTOs;

namespace GurukulPro.Application.Interfaces;

public interface IFinanceService
{
    Task<IEnumerable<FeeTypeDto>> GetFeeTypesAsync(Guid schoolId);
    Task<ServiceResult<FeeTypeDto>> CreateFeeTypeAsync(Guid schoolId, CreateFeeTypeDto dto);
    Task<ServiceResult<FeeTypeDto>> UpdateFeeTypeAsync(Guid id, CreateFeeTypeDto dto);
    Task<ServiceResult<bool>> DeleteFeeTypeAsync(Guid id);

    Task<PagedResult<FeeRecordDto>> GetFeeRecordsAsync(Guid schoolId, int page, int pageSize, Guid? studentId = null);
    Task<ServiceResult<FeeRecordDto>> CreateFeeRecordAsync(Guid schoolId, CreateFeeRecordDto dto);

    Task<PagedResult<ExpenseDto>> GetExpensesAsync(Guid schoolId, int page, int pageSize);
    Task<ServiceResult<ExpenseDto>> CreateExpenseAsync(Guid schoolId, CreateExpenseDto dto);
    Task<ServiceResult<bool>> DeleteExpenseAsync(Guid id);
}
