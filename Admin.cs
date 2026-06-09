using System;
using System.Collections.Generic;
using System.Text;

namespace warehouseaccounting
{
    public class Admin
    {
        private string username = "admin";
        private string password = "admin";

        public string Username { get { return username; } set { username = value; } }
        public string Password { get { return password; } set { password = value; } }
    }
}
