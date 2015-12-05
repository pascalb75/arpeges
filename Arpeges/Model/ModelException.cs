using System;
using System.Collections.Generic;
using System.Text;

namespace Arpeges.Model
{
    public class ModelException : Exception
    {
        ErrorId _error;

        object[] _parameters;

        //[Obsolete("This function must not be used any more")]
        public ModelException()
        {
        }

        public ModelException(ErrorId error, params object[] parameters)
        {
            _error = error;
            _parameters = (object[])parameters.Clone();
        }

        public override string ToString()
        {
            System.Resources.ResourceManager rm = new System.Resources.ResourceManager("Arpeges.Resources", typeof(ModelException).Assembly);
            string str0 = "ModelError"+((int)_error).ToString();
            string str = rm.GetString(str0, null);
            string str2 = string.Format(str, _parameters);
            return str2;
            //return string.Format(Resources.ModelError1000, _parameters);
        }
    }

    public enum ErrorId
    {
        DefinitionNameAlreadyUsed = 1000, // + name
    }
}
