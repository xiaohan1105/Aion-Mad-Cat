using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Database
{
    public enum PersistentState
    {
        None,
        New,
        UpdateRequired,
        Updated,
        Deleted
    }
}
