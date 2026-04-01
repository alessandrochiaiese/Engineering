namespace Language.NaturalProcessingLanguage.Processing.Steammin
{
    public class Among
    {
        public Among(System.String s, int substring_i, int result, System.String methodname, Snowball methodobject)
        {
            this.s_size = s.Length;
            this.s = s;
            this.substring_i = substring_i;
            this.result = result;
            this.methodobject = methodobject;
            if (methodname.Length == 0)
            {
                this.method = null;
            }
            else
            {
                try
                {
                    this.method = methodobject.GetType().GetMethod(methodname, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.DeclaredOnly, null, new System.Type[0], null);
                }
                catch (System.MethodAccessException e)
                {
                    // FIXME - debug message
                    this.method = null;
                }
            }
        }

        public int s_size; /* search string */
        public System.String s; /* search string */
        public int substring_i; /* index to longest matching substring */
        public int result; /* result of the lookup */
        public System.Reflection.MethodInfo method; /* method to use if substring matches */
        public Snowball methodobject; /* object to invoke method on */
    }
}
