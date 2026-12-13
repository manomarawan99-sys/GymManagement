using GymManagement.ViewModels.Plan;

namespace GymManagement.Services.Interfaces
{
    public interface IPlanService
    {

        Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default);
        Task<EditPlanViewModel?> GetPlantoUpdateAsync(int Id, CancellationToken ct = default);
        Task<bool> UpdatePlaneAsync(int Id, EditPlanViewModel plan, CancellationToken ct = default);
        Task<bool> ToggelActivationAsync(int Id, CancellationToken ct = default);
    }
}
