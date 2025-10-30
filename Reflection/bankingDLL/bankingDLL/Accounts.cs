using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bankingDLL
{
    enum AccountType { Current, PF, Savings }

    public abstract class Accounts
    {

        #region Variables
        public int var1 = 20;
        public string var2 = "Hello Variable";
        public int age;
        #endregion

        #region Properties
        public int accNo { get; set; }
        public string accName { get; set; } = " ";
        public double accBalanace { get; set; }
        public bool accIsActive { get; set; }
        #endregion

        #region Constructors
        public Accounts(int accNo, string accName, double accBalanace, bool accIsActive)
        {
            this.accNo = accNo;
            this.accName = accName;
            this.accBalanace = accBalanace;
            this.accIsActive = accIsActive;

            this.accBalanace = 2000;
        }

        public Accounts()
        {

            this.accBalanace = 2000;
        }

        #endregion

        #region Methods

        public double Deposit(double amount)
        {
            this.accBalanace += amount;
            return this.accBalanace;
        }

        public double Withdraw(double amount)
        {
            this.accBalanace -= amount;
            return this.accBalanace;
        }

        public double checkBalance()
        {
            return this.accBalanace;
        }

        #endregion

    }
}
