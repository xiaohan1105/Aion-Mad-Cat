namespace Common.Models.Maths
{
    public class RelationExVar
    {
        #region Varibales
        protected string m_name;
        protected int m_value;
        protected string m_relation;
        #endregion
        #region Properties
        public string Name => m_name;
        #endregion
        public RelationExVar(string method)
        {
            int index1 = method.IndexOfAny(new char[] { '=', '<', '>' });
            int index2 = method.LastIndexOfAny(new char[] { '=', '<', '>' }) + 1;
            m_name = method.Substring(0, index1);
            m_value = int.Parse(method.Substring(index2));
            m_relation = method.Substring(index1, index2 - index1);
        }
        public bool Valide(int value)
        {
            switch (m_relation)
            {
                case "==":
                    return value == m_value;
                case "!=":
                    return value != m_value;
                case "<":
                    return value < m_value;
                case ">":
                    return value > m_value;
                case "<=":
                case "=<":
                    return value <= m_value;
                case ">=":
                case "=>":
                    return value >= m_value;
                default:
                    return false;
            }
        }
    }
}
