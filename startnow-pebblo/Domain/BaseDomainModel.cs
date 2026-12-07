namespace startnow_pebblo.Domain
{
    public abstract class BaseDomainModel
    {
        public int MyProperty { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DateUpdated { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
