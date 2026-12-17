using System.Collections.Generic;
using System.Collections;
using System.Reflection;
using System;

namespace Mastery.Core.Utility
{
    public static class ClassUtility
    {
        public static T GetField<T>(object value, string field) => (T)value.GetType().GetField(field).GetValue(value);

        #region Class Copy

        public static T CopyClass<T>(T obj) => (T)CopyObject(obj);

        private static object CopyObject(object obj)
        {
            var type = obj.GetType();

            var copyObject = Activator.CreateInstance(type, nonPublic: true);

            foreach (FieldInfo fieldInfo in type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.FlattenHierarchy))
            {
                var value = fieldInfo.GetValue(obj);

                if (value == null) continue; // If Value is Null Skip.

                Type fieldType = fieldInfo.FieldType;

                if (fieldType.IsGenericType && fieldType.GetGenericTypeDefinition() == typeof(List<>)) //Is the Value a List?
                {
                    IList listCopy = (IList)Activator.CreateInstance(fieldType);

                    foreach (var item in (IEnumerable)value)
                    {
                        var copiedItem = item;

                        if (item != null && item.GetType().IsClass && item.GetType() != typeof(string))
                        {
                            copiedItem = CopyClass(item);
                        }

                        listCopy.Add(item != null ? Convert.ChangeType(copiedItem, copiedItem.GetType()) : null);
                    }

                    value = listCopy;
                }
                else if (fieldType.IsArray) //Is the Value a Array?
                {
                    Type elementType = fieldType.GetElementType();

                    if (value is Array array)
                    {
                        var arrayCopy = Array.CreateInstance(elementType, array.Length);

                        for (int i = 0; i < array.Length; i++)
                        {
                            var copiedItem = array.GetValue(i);

                            if (elementType.IsClass && elementType != typeof(string))
                            {
                                copiedItem = CopyClass(copiedItem);
                            }

                            arrayCopy.SetValue(copiedItem, i);
                        }

                        value = arrayCopy;
                    }
                }
                else if (HasDefaultConstructor(fieldType) == false && fieldType.IsClass && fieldType != typeof(string) && fieldType != typeof(UnityEngine.Texture2D)
                    && fieldType != typeof(Type) && fieldType != typeof(Verse.ModContentPack) || fieldType == typeof(Verse.VerbProperties)) value = CopyClass(value);
                else if (fieldType == typeof(UtilityCurve))
                {
                    var oldCurve = (UtilityCurve)value;

                    var newCurve = new UtilityCurve()
                    {
                        Curve = new Verse.SimpleCurve()
                    };

                    foreach (var point in oldCurve.Curve.Points)
                    {
                        newCurve.Curve.Add(point.x, point.y);
                    }

                    value = newCurve;
                }

                fieldInfo.SetValue(copyObject, value);
            }

            return copyObject;
        }

        private static bool HasDefaultConstructor(Type type)
        {
            return !type.IsAbstract && type.GetConstructor(Type.EmptyTypes) != null;
        }

        #endregion
    }
}