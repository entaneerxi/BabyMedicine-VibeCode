namespace BabyMedicine.Models
{
    public class DashboardViewModel
    {
        public TemperatureRecord? LastTemperature { get; set; }
        public List<TemperatureRecord> RecentTemperatures { get; set; } = new List<TemperatureRecord>();
        public List<MedicineRecord> ActiveMedicines { get; set; } = new List<MedicineRecord>();
        public List<MedicineRecord> RecentMedicines { get; set; } = new List<MedicineRecord>();
    }
}