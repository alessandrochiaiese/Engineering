using Mathematic.Matricial;
using Mathematic.Vectorial;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows.Forms.VisualStyles;

namespace Mathematic.Conversional
{
    /*
    static class Converter
    {
        static double ConvertBoolPlusMinus(bool o) => o ? 1 : -1;

        static double ConvertBoolOneZero(bool o) => o ? 1 : 0;

        static double ConvertEnum(Enum o) => (int)System.Convert.ChangeType(o, typeof(int));


       
        /// <summary>
         /// Make every effort to convert value into a type of T.
         /// </summary>
         /// <remarks>
         /// value is first converted to the enumerations UnderlyingType. This is because if value is a single or
         /// double then calling System.Enum.ToObject first will raise a conversion exception.
         /// </remarks>
         /// <typeparam name="T"></typeparam>
         /// <param name="value"></param>
         /// <returns></returns>
        static object ConvertToEnum(object value, Type type)
        {
            var numericValue = System.Convert.ChangeType(value, Enum.GetUnderlyingType(type));
            object enumValue = Enum.ToObject(type, numericValue);

            return enumValue;
        }

        static double ConvertNumber(object o)
        {

            if (o.GetType() == typeof(double))
                return (double)o;
            else if (o.GetType() == typeof(char))
                return (int)Encoding.ASCII.GetBytes(new char[] { (char)o })[0];
            else
            {
                var converter = TypeDescriptor.GetConverter(o.GetType());
                if (converter.CanConvertTo(typeof(double)))
                    return (double)converter.ConvertTo(o, typeof(double));
                else
                    throw new InvalidOperationException(string.Format("Cannot convert {0} to double!", o.GetType()));
            }
        }

        static double ConvertString(string o) => o.Length;

        static double Convert(object o)
        {
            Type t = o.GetType();
            TypeConverter converter = TypeDescriptor.GetConverter(t);
            if (converter.CanConvertTo(typeof(double)) || t == typeof(char))
                return ConvertNumber(o);
            else
            {
                if (t == typeof(string))
                    return ConvertString((string)o);
                else if (t == typeof(bool))
                    return ConvertBoolPlusMinus((bool)o);
                else if (t.BaseType == typeof(Enum))
                    return ConvertEnum((Enum)o);
                else
                    throw new InvalidCastException(string.Format("Cannot convert {0} to double", t));
            }
        }
               
        public static Vector Convert<T>(T o, Property[] features)
        {
            var t = typeof(T);

            // get true feature count
            var d = features
                        .Where(p => !(p is StringProperty)).Count() +
                    features
                        .Where(p => p is StringProperty)
                        .Aggregate(0, (no, p) => no += (p as StringProperty).Dictionary.Length);

            var X = new double[d];

            int i = 0;
            foreach (var f in features)
            {
                var item = Converter.GetItem<T>(o, f);

                if (f is StringProperty)
                {
                    var wc = GetWordCount((string)item, f as StringProperty);
                    for (int k = 0; k < wc.Length; k++)
                    {
                        X[i] = wc[k];
                        i++;
                    }
                }
                else
                {
                    X[i] = Converter.Convert(item);
                    i++;
                }
            }

            return new Vector(X);
        }

        public static Tuple<Matrix, Vector, TypeDescription> Convert<T>(IEnumerable<T> examples, TypeDescription description = null)
        {
            var t = typeof(T);

            // build up type descriptions along with dictionary
            if (description == null)
                description = GetDescription(t).BuildDictionaries<T>(examples);


            // number of examples
            var n = examples.Count();

            // this in essence counts all non-string properties singly
            // and adds the correspondin dictionary lengths for all
            // string features
            var d = description.Features
                        .Where(p => !(p is StringProperty)).Count() +
                    description.Features
                        .Where(p => p is StringProperty)
                        .Aggregate(0, (no, p) => no += (p as StringProperty).Dictionary.Length);

            var X = new double[n, d];
            var Y = new double[n];
            int i = 0;

            foreach (var example in examples)
            {
                int j = 0;
                foreach (var f in description.Features)
                {
                    var item = Converter.GetItem<T>(example, f);

                    if (f is StringProperty)
                    {
                        var s = f as StringProperty;

                        var wc = GetWordCount((string)item, s);
                        for (int k = 0; k < wc.Length; k++)
                        {
                            X[i, j] = wc[k];
                            j++;
                        }

                    }
                    else
                    {
                        X[i, j] = Converter.Convert(item);
                        j++;
                    }
                }

                // getting label
                var y = Converter.GetItem<T>(example, description.Label);
                Y[i] = Converter.Convert(y);

                i++;
            }



            // create vectors for each example
            return new Tuple<Matrix, Vector, TypeDescription>(
                        new Matrix(X),
                        new Vector(Y),
                        description);
        }

        public static Matrix Convert<T>(IEnumerable<T> examples, Property[] features)
        {
            // type of item
            var t = typeof(T);

            // number of examples
            var n = examples.Count();

            // number of features
            var d = features
                        .Where(p => !(p is StringProperty)).Count() +
                    features
                        .Where(p => p is StringProperty)
                        .Aggregate(0, (no, p) => no += (p as StringProperty).Dictionary.Length);

            // setting up matrix array
            var X = new double[n, d];
            int i = 0;

            foreach (var example in examples)
            {
                int j = 0;
                foreach (var f in features)
                {
                    var item = Converter.GetItem<T>(example, f);

                    if (f is StringProperty)
                    {
                        var s = f as StringProperty;

                        var wc = GetWordCount((string)item, s);
                        for (int k = 0; k < wc.Length; k++)
                        {
                            X[i, j] = wc[k];
                            j++;
                        }

                    }
                    else
                    {
                        X[i, j] = Converter.Convert(item);
                        j++;
                    }
                }

                i++;
            }

            return new Matrix(X);
        }

        static T SetItem<T>(T example, Property property, object value)
        {
            if (property.isMethod)
                throw new InvalidOperationException("Cannot set the value of a method!");

            var p = typeof(T).GetProperty(property.Name, property.Type);

            if (!p.PropertyType.IsEnum)
            {
                if (p.PropertyType == typeof(bool) && value.GetType() == typeof(double))
                    p.SetValue(example, (double)value > 0, null);
                else
                    p.SetValue(example, System.Convert.ChangeType(value, property.Type), null);
            }
            else
            {
                p.SetValue(example, Converter.ConvertToEnum(value, property.Type), null);
            }
            return example;
        }
    }*/
}
