using RaceRoomEngineer.Models;

namespace RaceRoomEngineer.Logic
{
    public class Spotter
    {
        private bool _wasCarLeft;
        private bool _wasCarRight;

        public string? ProcessTelemetry(TelemetryData data)
        {
            bool leftNow = data.CarLeft;
            bool rightNow = data.CarRight;

            string? message = null;

            if (leftNow && !_wasCarLeft && rightNow && !_wasCarRight)
                message = "Three wide, mucho ojo";
            else if (leftNow && !_wasCarLeft)
                message = "Está en la izquierda";
            else if (rightNow && !_wasCarRight)
                message = "Ojo a la derecha";
            else if ((!leftNow && _wasCarLeft) || (!rightNow && _wasCarRight))
                message = "Libres los laterales";

            _wasCarLeft = leftNow;
            _wasCarRight = rightNow;

            return message;
        }
    }
}