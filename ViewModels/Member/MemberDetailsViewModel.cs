namespace GymManagement.ViewModels.Member
{
    public class MemberDetailsViewModel : MemberViewModel
    {
        public string DateOfBirth { get; set; }
        public string Address { get; set; }
        public string? PlanName { get; set; }
        public string? MemberShipStatus { get; set; }
        public object MembershipStatus { get; internal set; }
        public string? MemberShipStartDate { get; set; }
        public object? MembershipStartDate { get; internal set; }
        public string? MemberShipEndDate { get; set; }
        public object? MembershipEndDate { get; internal set; }
    }
}
