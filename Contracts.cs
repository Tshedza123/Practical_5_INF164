using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace u5156013_Practical_5_INF164
{
    public class Contracts
    {
        // Data members
        private string mClientName;
        private string mClientSurname;
        private string mDeviceName;
        private DateTime mContractDate;
        private int mMonthsRemaining;

        // Default constructor
        public Contracts()
        {
            mClientName = "";
            mClientSurname = "";
            mDeviceName = "";
            mContractDate = DateTime.Now;
            mMonthsRemaining = 0;
        }

        // Parameterized constructor
        public Contracts(string clientName, string clientSurname, string deviceName, DateTime contractDate, int monthsRemaining)
        {
            mClientName = clientName;
            mClientSurname = clientSurname;
            mDeviceName = deviceName;
            mContractDate = contractDate;
            mMonthsRemaining = monthsRemaining;
        }
        // Properties
        public string ClientName
        {
            get { return mClientName; }
            set { mClientName = value; }
        }

        public string ClientSurname
        {
            get { return mClientSurname; }
            set { mClientSurname = value; }
        }

        public string DeviceName
        {
            get { return mDeviceName; }
            set { mDeviceName = value; }
        }
        public DateTime ContractDate
        {
            get { return mContractDate; }
            set { mContractDate = value; }
        }

        public int MonthsRemaining
        {
            get { return mMonthsRemaining; }
            set { mMonthsRemaining = value; }
        }

        // Method to extend contract by 3 months
        public void ExtendContract()
        {
            mMonthsRemaining += 3;
        }
    }
}
