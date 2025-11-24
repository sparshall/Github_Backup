using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace wdjrnltopmw.Options
{
    public class DRAFileIOOptions
    {
        public string OutPutPath { get; set; }
        public string OutPutFile { get; set; }
        public string InputFilepath { get; set; }
        public string InputFileName { get; set; }
        public string JournalRecordNumberPrefix { get; set; }
    }
}
