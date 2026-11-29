using System;
using System.Collections;
using System.Windows.Forms;
using Model;

namespace UI
{
    public partial class GuestBookingModal : Form
    {
        private readonly RoomModel _room;

        public DateTime SelectedCheckIn => dtpCheckInDate.Value.Date
            .AddHours(dtpCheckInTime.Value.Hour)
            .AddMinutes(dtpCheckInTime.Value.Minute);

        public DateTime SelectedCheckOut => dtpCheckOutDate.Value.Date
            .AddHours(dtpCheckOutTime.Value.Hour)
            .AddMinutes(dtpCheckOutTime.Value.Minute);

        public GuestBookingModal(RoomModel room, DateTime? initialCheckIn = null, DateTime? initialCheckOut = null)
        {
            InitializeComponent();
            _room = room ?? new RoomModel();

            lblRoomSummary.Text = $"{_room.RoomType} Room #{_room.RoomNumber}  •  PHP {_room.PricePerNight:N2} / night";

            DateTime start = initialCheckIn ?? DateTime.Today.AddHours(14);
            DateTime end = initialCheckOut ?? DateTime.Today.AddDays(1).AddHours(12);
            if (end <= start) end = start.AddDays(1);

            dtpCheckInDate.MinDate = DateTime.Today;
            dtpCheckInDate.Value = start.Date < DateTime.Today ? DateTime.Today : start.Date;
            dtpCheckInTime.Value = DateTime.Today.AddHours(start.Hour).AddMinutes(start.Minute);

            dtpCheckOutDate.MinDate = DateTime.Today;
            dtpCheckOutDate.Value = end.Date < dtpCheckInDate.Value.Date ? dtpCheckInDate.Value.Date.AddDays(1) : end.Date;
            dtpCheckOutTime.Value = DateTime.Today.AddHours(end.Hour).AddMinutes(end.Minute);

            dtpCheckInDate.ValueChanged += (s, e) =>
            {
                if (dtpCheckOutDate.Value.Date < dtpCheckInDate.Value.Date)
                    dtpCheckOutDate.Value = dtpCheckInDate.Value.Date.AddDays(1);
                RecalculateTotal();
            };

            dtpCheckInTime.ValueChanged += (s, e) => RecalculateTotal();
            dtpCheckOutDate.ValueChanged += (s, e) => RecalculateTotal();
            dtpCheckOutTime.ValueChanged += (s, e) => RecalculateTotal();

            RecalculateTotal();
        }

        private void RecalculateTotal()
        {
            TimeSpan duration = SelectedCheckOut - SelectedCheckIn;
            int nights = duration.TotalHours <= 0
                ? 1
                : Math.Max(1, (int)Math.Ceiling(duration.TotalHours / 24.0));

            decimal total = nights * _room.PricePerNight;
            lblTotalEstimate.Text = $"Total ({nights} {(nights == 1 ? "Night" : "Nights")}): PHP {total:N2}";
        }

        private bool IsRoomAvailableForWindow(DateTime checkIn, DateTime checkOut)
        {
            if (string.Equals(_room.Status, "Maintenance", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(_room.Status, "Out of Service", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            var controllerType = Type.GetType("BusinessLogic.Controller.ReservationController, BusinessLogic");
            if (controllerType == null) return true;

            object? controllerInstance = Activator.CreateInstance(controllerType);
            var getAllMethod = controllerType.GetMethod("GetAllReservations")
                           ?? controllerType.GetMethod("GetReservations");

            if (controllerInstance == null || getAllMethod == null) return true;

            if (getAllMethod.Invoke(controllerInstance, null) is IEnumerable reservations)
            {
                foreach (var res in reservations)
                {
                    if (res == null) continue;
                    var t = res.GetType();

                    object? roomIdObj = t.GetProperty("RoomId")?.GetValue(res);
                    if (roomIdObj is not int roomId || roomId != _room.RoomId) continue;

                    string? status = t.GetProperty("Status")?.GetValue(res)?.ToString();
                    if (!string.IsNullOrWhiteSpace(status) &&
                        (status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase) ||
                         status.Equals("Canceled", StringComparison.OrdinalIgnoreCase) ||
                         status.Equals("Checked-Out", StringComparison.OrdinalIgnoreCase) ||
                         status.Equals("CheckedOut", StringComparison.OrdinalIgnoreCase)))
                    {
                        continue;
                    }

                    object? inObj = t.GetProperty("CheckInDate")?.GetValue(res) ?? t.GetProperty("CheckIn")?.GetValue(res);
                    object? outObj = t.GetProperty("CheckOutDate")?.GetValue(res) ?? t.GetProperty("CheckOut")?.GetValue(res);

                    if (inObj is DateTime existingIn && outObj is DateTime existingOut)
                    {
                        if (existingIn < checkOut && existingOut > checkIn)
                        {
                            return false;
                        }
                    }
                }
            }

            return true;
        }

        private void btnConfirmBooking_Click(object? sender, EventArgs e)
        {
            DateTime checkIn = SelectedCheckIn;
            DateTime checkOut = SelectedCheckOut;

            if (checkOut <= checkIn)
            {
                MessageBox.Show(
                    "Check-out date and time must be later than check-in date and time.",
                    "Invalid Date & Time",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!IsRoomAvailableForWindow(checkIn, checkOut))
            {
                MessageBox.Show(
                    $"Room #{_room.RoomNumber} is already reserved during {checkIn:MMM dd, hh:mm tt} to {checkOut:MMM dd, hh:mm tt}. Please choose another time or room.",
                    "Room Unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }


            TimeSpan duration = checkOut - checkIn;
            int nights = Math.Max(1, (int)Math.Ceiling(duration.TotalHours / 24.0));
            decimal total = nights * _room.PricePerNight;

            MessageBox.Show(
                $"Reservation submitted!\n" +
                $"Room: {_room.RoomType} #{_room.RoomNumber}\n" +
                $"Check-In: {checkIn:MMM dd, yyyy hh:mm tt}\n" +
                $"Check-Out: {checkOut:MMM dd, yyyy hh:mm tt}\n" +
                $"Estimated Total: PHP {total:N2}",
                "Reservation Confirmed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
        private void btnCancel_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}   