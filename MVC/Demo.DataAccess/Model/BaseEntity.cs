using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DataAccess.Model
{
    public class BaseEntity
    {
        public int Id { get; set; }  //pk
        public int CreatedBy { get; set; }  //userid
        public DateTime CreateOn { get; set; }  
        public int LastModifiedBy {  get; set; }   // userid
        public DateTime LastModificationOn { get; set; }
        public bool IsDeleted { get; set; }

    }
}
