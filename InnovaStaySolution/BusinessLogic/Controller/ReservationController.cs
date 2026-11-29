using System;
using System.Collections.Generic;
using BusinessLogic.Repository;
using Model;

namespace BusinessLogic.Controller
{
    public class ReservationController
    {
        private readonly ReservationRepository _repository;

        public ReservationController()
        {
            _repository = new ReservationRepository();
        }

        public ReservationController(ReservationRepository repository)
        {
            _repository = repository ?? new ReservationRepository();
        }

        public int CalculateBillableNights(DateTime checkInDate, DateTime checkOutDate)
        {
            return ReservationRepository.CalculateBillableNights(checkInDate, checkOutDate);
        }

        public bool IsRoomAvailable(int roomId, DateTime checkInDate, DateTime checkOutDate, int? excludeReservationId = null)
        {
            return _repository.IsRoomAvailable(roomId, checkInDate, checkOutDate, excludeReservationId);
        }

        public (bool Success, string Message, int ReservationId) CreateReservation(ReservationModel model)
        {
            if (model == null)
                return (false, "Reservation details are required.", 0);

            // Same-day stays are allowed as long as CheckOutDate time is strictly after CheckInDate time
            if (model.CheckOutDate <= model.CheckInDate)
                return (false, "Check-out time must be later than check-in time.", 0);

            if (!IsRoomAvailable(model.RoomId, model.CheckInDate, model.CheckOutDate))
                return (false, "Selected room is already booked during that time window.", 0);

            return _repository.CreateReservation(model);
        }

        public (bool Success, string Message) AddReservation(ReservationModel model)
        {
            var result = CreateReservation(model);
            return (result.Success, result.Message);
        }

        public List<ReservationModel> GetRecentReservations(int limit = 500)
        {
            return _repository.GetRecentReservations(limit);
        }

        public List<ReservationModel> GetPendingCheckIns()
        {
            return _repository.GetPendingCheckIns();
        }

        public List<ReservationModel> GetActiveStays()
        {
            return _repository.GetActiveStays();
        }

        public (bool Success, string Message) CheckInGuest(int reservationId, int roomId)
        {
            return _repository.CheckInGuest(reservationId, roomId);
        }

        public (bool Success, string Message) CheckOutGuest(int reservationId, int roomId)
        {
            return _repository.CheckOutGuest(reservationId, roomId);
        }
    }
}