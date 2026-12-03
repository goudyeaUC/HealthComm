namespace HealthCommShared.DTOs
{
    // Defines hotpital wait time and the information shared between the backend and frontend.
    public class HospitalWaitTimeDTO
    {
        // Store hospital name, location, and estimated wait-time.
        public string Name { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public int EstimatedWaitTimeMinutes { get; set; }

        public string Status { get; set; } = "Simulated";
        
        // Records date & time when the wait time information was last updated.
        public DateTimeOffset LastUpdated { get; set; }
    }
}
