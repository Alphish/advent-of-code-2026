namespace AdventOfCode.Day7;

public class EquationSystem
{
    public List<string> Variables { get; } = new List<string>();
    public Dictionary<string, int> IndexByVariable { get; } = new Dictionary<string, int>();
    public Dictionary<string, (int X, int Y)> ResolvedValues { get; } = new Dictionary<string, (int X, int Y)>();

    private List<EquationRow> EquationRows { get; set; } = new List<EquationRow>();

    public void RegisterVariable(string variable)
    {
        if (IndexByVariable.ContainsKey(variable))
            return;

        IndexByVariable[variable] = Variables.Count;
        Variables.Add(variable);
    }

    public void AddEquation(KeyValuePair<string, int>[] terms, int xsum, int ysum)
    {
        var allTerms = new decimal[Variables.Count];
        foreach (var term in terms)
        {
            var idx = IndexByVariable[term.Key];
            allTerms[idx] = term.Value;
        }
        var row = new EquationRow(allTerms, xsum, ysum);
        EquationRows.Add(row);
    }

    public void Solve()
    {
        // produce the row echelon form by eliminating additional rows with the same leading index
        for (var leadingIndex = 0; leadingIndex < Variables.Count; leadingIndex++)
        {
            var rowsToEliminate = EquationRows.Where(row => row.LeadingIndex == leadingIndex).OrderBy(row => row.TermCount).ToList();
            if (rowsToEliminate.Count <= 1)
                continue;

            var referenceRow = rowsToEliminate[0];
            referenceRow.Normalize();
            foreach (var eliminatedRow in rowsToEliminate.Skip(1))
            {
                eliminatedRow.EliminateWith(referenceRow);
            }
        }

        // reduce terms by eliminating contents of the later leading index rows from the earlier leading index rows
        var remainingRows = EquationRows.Where(row => row.TermCount > 0).OrderByDescending(row => row.LeadingIndex).ToList();
        for (var i = 0; i < remainingRows.Count; i++)
        {
            remainingRows[i].Normalize();
            for (var j = i + 1; j < remainingRows.Count; j++)
            {
                remainingRows[j].EliminateWith(remainingRows[i]);
            }
        }

        // find rows that had been reduced to a single variable, use the row sum to get the variable
        // the row should be normalised at this point in the second elimination loop
        var resolvedRows = remainingRows.Where(row => row.TermCount == 1).ToList();
        foreach (var row in resolvedRows)
        {
            var varname = Variables[row.LeadingIndex];
            ResolvedValues[varname] = ((int)row.XSum, (int)row.YSum);
        }
    }

    private class EquationRow
    {
        public decimal[] Terms { get; set; }
        public decimal XSum { get; set; }
        public decimal YSum { get; set; }

        public int TermCount { get; set; }
        public int LeadingIndex { get; set; }

        public EquationRow(decimal[] terms, int xsum, int ysum)
        {
            Terms = terms;
            XSum = xsum;
            YSum = ysum;

            TermCount = 0;
            LeadingIndex = terms.Length;
            for (var i = 0; i < terms.Length; i++)
            {
                if (Terms[i] != 0)
                {
                    if (TermCount == 0)
                        LeadingIndex = i;

                    TermCount += 1;
                }
            }
        }

        public void Normalize()
        {
            var referenceValue = Terms[LeadingIndex];
            if (referenceValue == 1)
                return;

            Terms = Terms.Select(term => term / referenceValue).ToArray();
            XSum /= referenceValue;
            YSum /= referenceValue;
        }

        public void EliminateWith(EquationRow baseRow)
        {
            if (baseRow == this)
                return;

            var referenceValue = Terms[baseRow.LeadingIndex];
            if (referenceValue == 0)
                return;

            var subtractedTerms = baseRow.Terms.Select(term => term * referenceValue).ToArray();
            TermCount = 0;
            LeadingIndex = Terms.Length;
            for (var i = 0; i < Terms.Length; i++)
            {
                Terms[i] -= subtractedTerms[i];

                if (Terms[i] != 0)
                {
                    if (TermCount == 0)
                        LeadingIndex = i;

                    TermCount += 1;
                }
            }

            XSum -= baseRow.XSum * referenceValue;
            YSum -= baseRow.YSum * referenceValue;
        }
    }
}
