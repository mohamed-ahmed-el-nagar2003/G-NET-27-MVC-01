using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.DAL.Models
{
    public abstract class GymUser : BaseEntity
    {
        public string Name { get; set; }
        public string Email { get; set; }   
        public string Phone { get; set; }            

        public DateOnly? DateOfBirth { get; set; }

        // Gender

        public  Gender Gender { get; set; }  
        // Address
        public Address Address { get; set; }
    }

    [Owned]
    public class Address
    {
        public string Street { get; set; }
        public string City  { get; set; }

        public int BuilingNumber { get; set; }
    }

}
