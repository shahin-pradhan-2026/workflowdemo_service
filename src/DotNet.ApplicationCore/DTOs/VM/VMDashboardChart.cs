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
    using System.Collections;
    using System.ComponentModel.DataAnnotations.Schema;

    public class VMDashboardChart
    {
        public string Name { get; set; }
        public string DataValues { get; set; }
        public string ColorCode { get; set; }

        [NotMapped] 
        public int[] Data
        {
            get
            {
                if (DataValues == null)
                    return new int[0];

                // Split the comma-separated values and convert them to integers
                return DataValues.Split(',').Select(int.Parse).ToArray();
            }
            set
            {
                // Setter logic if needed
            }
        }
    }
    public class VMDashboardChartWithArrayList
    {
        public string Name { get; set; }
        public string Color { get; set; }
        public int[] Data { get; set; }
        //public ArrayList DataValuesArrayList { get; set; }
    }



}