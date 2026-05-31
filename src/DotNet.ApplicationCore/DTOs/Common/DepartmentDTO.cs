using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static DotNet.ApplicationCore.Utils.Enums.GlobalEnum;
using DotNet.ApplicationCore.Entities;

namespace DotNet.ApplicationCore.DTOs.Common
{
    public class DepartmentDTO : Department
    {
        public bool? HasChild { get; set; }
        public List<Department> ChildList { get; set; }
    }
}
