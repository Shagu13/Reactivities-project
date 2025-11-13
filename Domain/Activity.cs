using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Activity // by Default the class is internal if no access modifier is specified, set it to public to access it from other projects
    {
        // prop(property) and it will suggest the property snippet
        // public Guid could have been used but string is more flexible for IDs and Guid can be represented as string
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public required string Title { get; set; }   // this makes Title a required property and it must be initialized,can not be null
        public DateTime Date { get; set; }  
        public required string Description { get; set; }
        public required string Category { get; set; }
        public bool IsCancelled { get; set; }

        // location props(properties)
        public required string City { get; set; }
        public required string Venue { get; set; } // venue in other words is the specific location within the city
        public double Latitude { get; set; }
        public double Longitude { get; set; }


        // navigation properties
        public ICollection<ActivityAttendee> Attendees { get; set; } = [];
    }
}
