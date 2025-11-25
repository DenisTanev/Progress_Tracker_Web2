using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Common.Entities
{
    public class Project
    {
        public int Id { get; set; }
        public int OwnerId {  get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public User Owner {  get; set; }
        public List<User> Members { get; set; }
    }
}
