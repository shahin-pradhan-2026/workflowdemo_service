using DotNet.ApplicationCore.Entities;
using DotNet.ApplicationCore.Utils;
using DotNet.ApplicationCore.Utils.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using static DotNet.ApplicationCore.Utils.Enums.GlobalEnum;

namespace DotNet.ApplicationCore.DTOs.VM         
{
    public class VMAlertImage
    {
        public int AlertImageID { get; set; }
        public string Title { get; set; }
        public string FileName { get; set; }
        public string FileFormat { get; set; }
        public string ImageUrl { get; set; }


    }

}