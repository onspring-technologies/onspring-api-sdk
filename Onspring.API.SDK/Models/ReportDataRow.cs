#region Copyright
// /* 
//  * Onspring API SDK
//  * Copyright (c) 2010, 2016 Onspring Technologies, LLC. All Rights Reserved.
//  * 
//  *  
// */
#endregion
using Onspring.API.SDK.Json;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Onspring.API.SDK.Models
{
    public class ReportDataRow
    {
        public int RecordId { get; set; }

        [JsonConverter(typeof(ReportDataCellsJsonConverter))]
        public List<object> Cells { get; set; }
    }
}