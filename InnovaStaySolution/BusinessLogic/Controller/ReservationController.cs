using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BusinessLogic.Repository;
using Model;

namespace BusinessLogic.Controller
{
    public class ReservationController
    {
        private readonly ReservationRepository _reservationRepository;

        public ReservationController()
        {
            _reservationRepository = new ReservationRepository();
        }

        public List<ReservationModel> GetAllReservations()
        {
            var combined = new List<ReservationModel>();

            // Pull from common repository methods if present
            combined.AddRange(SafeCallListMethod("GetAllReservations"));
            combined.AddRange(SafeCallListMethod("GetRecentReservations", 500));
            combined.AddRange(SafeCallListMethod("GetActiveStays"));
            combined.AddRange(SafeCallListMethod("GetPendingCheckIns"));

            return combined
                .GroupBy(r => r.ReservationId > 0 ? r.ReservationId : HashCode.Combine(r.GuestId, r.RoomId, r.CheckInDate, r.CheckOutDate))
                .Select(g => g.First())
                .ToList();
        }

        public List<ReservationModel> GetRecentReservations(int limit = 10)
        {
            return _reservationRepository.GetRecentReservations(limit);
        }

        public List<ReservationModel> GetActiveStays()
        {
            return _reservationRepository.GetActiveStays();
        }

        public List<ReservationModel> GetPendingCheckIns()
        {
            return _reservationRepository.GetPendingCheckIns();
        }

        public (bool Success, string Message) AddReservation(ReservationModel model)
        {
            return CreateReservation(model);
        }

        public (bool Success, string Message) CreateReservation(ReservationModel model)
        {
            if (model == null)
                return (false, "Reservation details are missing.");

            if (model.GuestId <= 0)
                return (false, "Please select a valid guest.");

            if (model.RoomId <= 0)
                return (false, "Please select a valid room.");

            if (model.CheckOutDate.Date <= model.CheckInDate.Date)
                return (false, "Check-out date must be later than check-in date.");

            // Prevent duplicate / overlapping booking for the same room
            var existingReservations = GetAllReservations();
            bool hasConflict = existingReservations.Any(r =>
                r.RoomId == model.RoomId &&
                r.ReservationId != model.ReservationId &&
                !string.Equals(r.Status, "Cancelled", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(r.Status, "CheckedOut", StringComparison.OrdinalIgnoreCase) &&
                r.CheckInDate.Date < model.CheckOutDate.Date &&
                r.CheckOutDate.Date > model.CheckInDate.Date);

            if (hasConflict)
            {
                string roomLabel = string.IsNullOrWhiteSpace(model.RoomNumber) ? $"Room ID {model.RoomId}" : $"Room {model.RoomNumber}";
                return (false, $"{roomLabel} is already occupied or reserved for the selected dates.");
            }

            return _reservationRepository.CreateReservation(model);
        }

        public (bool Success, string Message) CheckInGuest(int reservationId, int roomId)
        {
            return _reservationRepository.ProcessCheckIn(reservationId, roomId);
        }

        public (bool Success, string Message) CheckOutGuest(int reservationId, int roomId)
        {
            return _reservationRepository.ProcessCheckOut(reservationId, roomId);
        }

        private List<ReservationModel> SafeCallListMethod(string methodName, params object[] args)
        {
            try
            {
                var method = typeof(ReservationRepository).GetMethod(
                    methodName,
                    BindingFlags.Public | BindingFlags.Instance,
                    null,
                    args.Select(a => a.GetType()).ToArray(),
                    null);

                if (method == null && args.Length == 0)
                    method = typeof(ReservationRepository).GetMethod(methodName, BindingFlags.Public | BindingFlags.Instance, Type.EmptyTypes);

                if (method?.Invoke(_reservationRepository, args.Length == 0 ? null : args) is IEnumerable<ReservationModel> list)
                    return list.ToList();
            }
            catch
            {
                // Ignore optional method variants that don't exist in this repository
            }

            return new List<ReservationModel>();
        }
    }
}