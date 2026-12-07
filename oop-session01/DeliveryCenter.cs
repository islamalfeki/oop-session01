using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session01
{
    internal struct DeliveryCenter
    {
        private Shipment[] ShipmentList = new Shipment[10] ;

        public DeliveryCenter()
        {
        }

        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= ShipmentList.Length)
                {
                    return default;
                }
                else
                    return ShipmentList[index];
            }
            set
            {
                if (index < 0 || index >= ShipmentList.Length)
                    return;
                ShipmentList[index] = value;
            }
        }

        public  Shipment this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    return default;
                for ( int i = 0 ; i < ShipmentList.Length ; i++)
                {
                    if (ShipmentList[i].TrackingCode == trackingCode)
                    {

                        return ShipmentList[i];
                    }
                }
              return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {

            for(int i = 0 ;i < ShipmentList.Length; i++)
            {
                if (ShipmentList[i].TrackingCode == null)
                {
                    ShipmentList[i] = shipment;
                    return true;
                }

            }
            return false;

        }
    }
}
