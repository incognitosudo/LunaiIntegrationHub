using LunaiIntegrationHub.Models;

namespace LunaiIntegrationHub.Data
{
    // # InMemoryStore simulates a database to keep project 1-hour friendly
    public static class InMemoryStore
    {
        // # Seed fictional data
        public static List<AppointmentDto> Appointments = new()
        {
            new AppointmentDto { AppointmentId = 1, PatientName = "Ava Santos", AppointmentDate = DateTime.Today.AddDays(1), Status = "Completed" },
            new AppointmentDto { AppointmentId = 2, PatientName = "Noah Rivera", AppointmentDate = DateTime.Today.AddDays(2), Status = "No-Show" }
        };

        public static List<InventoryItemDto> Inventory = new()
        {
            new InventoryItemDto { ItemId = 1, ItemName = "Disposable Face Cradle Covers", QuantityOnHand = 120 },
            new InventoryItemDto { ItemId = 2, ItemName = "Massage Oil (Unscented)", QuantityOnHand = 24 }
        };

        public static List<ChangeRequestDto> ChangeRequests = new();
    }
}
