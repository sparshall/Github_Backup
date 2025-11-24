
﻿namespace wdstutopncdemog.Options;

public class StudentFilterOptions
{
	public bool FilterForTestCases { get; set; }
	public int BatchSize { get; set; } = int.MaxValue;
}