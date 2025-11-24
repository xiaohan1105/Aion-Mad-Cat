using System.Collections.Generic;

namespace Common.Models.Maths
{
    public class ParenthesesExVar
    {
        #region Variables
        protected RelationExVar m_relationExVar;
        protected string m_relation;
        protected ParenthesesExVar m_parenthesesFirstExVar;
        protected ParenthesesExVar m_parenthesesSecondExVar;
        protected string m_method;
        #endregion
        #region Properties
        public IEnumerable<string> VariableNames
        {
            get
            {
                HashSet<string> names = new HashSet<string>();
                GetName(ref names);
                return names;
            }
        }
        #endregion
        public ParenthesesExVar(string method) : this(method, false)
        {

        }
        protected ParenthesesExVar(string method, bool child)
        {
            m_method = method.Replace("&amp;", "&").Replace("&lt;", "<").Replace("&gt;", ">").Replace(" ", null);

            if (m_method.StartsWith("((") && m_method.EndsWith("))") && !child) m_method = m_method.Substring(1, m_method.Length - 2);

            int index1;
            if (m_method.IndexOf("&&") != -1)//Have and
            {
                m_relation = "&&";
                ChoiceFirstSecond(m_method);
            }
            else if (m_method.IndexOf("||") != -1)//Have or
            {
                m_relation = "||";
                ChoiceFirstSecond(m_method);
            }
            else if ((index1 = m_method.IndexOf('(')) != -1)
            {
                int index2 = m_method.LastIndexOf(')');
                m_parenthesesFirstExVar = new ParenthesesExVar(m_method.Substring(index1 + 1, index2 - index1 - 1), true);
            }
            else
            {
                m_relationExVar = new RelationExVar(m_method);
            }
        }
        public bool Valide(Dictionary<string, int> variables)
        {
            switch (m_relation)
            {
                case "&&":
                    return m_parenthesesFirstExVar.Valide(variables) && m_parenthesesSecondExVar.Valide(variables);
                case "||":
                    return m_parenthesesFirstExVar.Valide(variables) || m_parenthesesSecondExVar.Valide(variables);
                default:
                    return m_relationExVar?.Valide(variables[m_relationExVar.Name]) ?? m_parenthesesFirstExVar.Valide(variables);
            }
        }
        protected void GetName(ref HashSet<string> names)
        {
            if (m_relationExVar != null)
                names.Add(m_relationExVar.Name);
            m_parenthesesFirstExVar?.GetName(ref names);
            m_parenthesesSecondExVar?.GetName(ref names);
        }
        void ChoiceFirstSecond(string method)
        {
            int index1 = method.IndexOfAny(new char[] { '&', '|' });
            string first = method.Substring(0, index1);
            string second = method.Substring(index1 + 2);
            if ((index1 = second.IndexOf('(')) != -1)
            {
                int index2 = second.LastIndexOf(')');
                m_parenthesesFirstExVar = new ParenthesesExVar(first, true);
                m_parenthesesSecondExVar = new ParenthesesExVar(second.Substring(index1, index2 - index1 + 1), true);
            }
            else if ((index1 = first.IndexOf('(')) != -1)
            {
                int index2 = first.LastIndexOf(')');
                m_parenthesesSecondExVar = new ParenthesesExVar(second, true);
                m_parenthesesFirstExVar = new ParenthesesExVar(first.Substring(index1, index2 - index1 + 1), true);
            }
            else
            {
                m_parenthesesFirstExVar = new ParenthesesExVar(first, true);
                m_parenthesesSecondExVar = new ParenthesesExVar(second, true);
            }
        }
    }
}
