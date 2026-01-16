using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using Syncfusion.UITestHelpers.Core;

namespace Syncfusion.UITestHelpers.AssertVerification
{
    /// <summary>
    /// Helper extensions for assertions with automatic logging and report integration
    /// </summary>
    public static class AssertHelperExtensions
    {
        /// <summary>
        /// Assert that two values are equal and log the result
        /// </summary>
        public static void AssertAreEqual<T>(this IApp app, T expected, T actual, string message = "", [CallerMemberName] string assertName = "")
        {
            var assertAction = new AssertAction
            {
                ActionName = $"AssertAreEqual: {assertName}",
                AssertType = "AreEqual",
                Timestamp = DateTime.Now
            };

            try
            {
                ClassicAssert.AreEqual(expected, actual, message);
                assertAction.Status = "Passed";
                assertAction.Message = string.IsNullOrEmpty(message) 
                    ? $"Expected: {expected}, Actual: {actual} - Values are equal" 
                    : message;
                assertAction.ConsoleOutput = $"✓ Assert Passed: Expected '{expected}' equals Actual '{actual}'";
            }
            catch (AssertionException ex)
            {
                assertAction.Status = "Failed";
                assertAction.Message = ex.Message;
                assertAction.ConsoleOutput = $"✗ Assert Failed: Expected '{expected}' but got '{actual}'\n{ex.Message}";
                assertAction.StackTrace = ex.StackTrace ?? string.Empty;
                throw;
            }
            finally
            {
                assertAction.DurationMs = (int)(DateTime.Now - assertAction.Timestamp).TotalMilliseconds;
                AssertLogger.LogAssert(assertAction);
            }
        }

        /// <summary>
        /// Assert that a condition is true and log the result
        /// </summary>
        public static void AssertIsTrue(this IApp app, bool condition, string message = "", [CallerMemberName] string assertName = "")
        {
            var assertAction = new AssertAction
            {
                ActionName = $"AssertIsTrue: {assertName}",
                AssertType = "IsTrue",
                Timestamp = DateTime.Now
            };

            try
            {
                ClassicAssert.IsTrue(condition, message);
                assertAction.Status = "Passed";
                assertAction.Message = string.IsNullOrEmpty(message) ? "Condition is true" : message;
                assertAction.ConsoleOutput = "✓ Assert Passed: Condition is true";
            }
            catch (AssertionException ex)
            {
                assertAction.Status = "Failed";
                assertAction.Message = ex.Message;
                assertAction.ConsoleOutput = $"✗ Assert Failed: Condition is false\n{ex.Message}";
                assertAction.StackTrace = ex.StackTrace ?? string.Empty;
                throw;
            }
            finally
            {
                assertAction.DurationMs = (int)(DateTime.Now - assertAction.Timestamp).TotalMilliseconds;
                AssertLogger.LogAssert(assertAction);
            }
        }

        /// <summary>
        /// Assert that a value is not null and log the result
        /// </summary>
        public static void AssertIsNotNull<T>(this IApp app, T obj, string message = "", [CallerMemberName] string assertName = "")
        {
            var assertAction = new AssertAction
            {
                ActionName = $"AssertIsNotNull: {assertName}",
                AssertType = "IsNotNull",
                Timestamp = DateTime.Now
            };

            try
            {
                ClassicAssert.IsNotNull(obj, message);
                assertAction.Status = "Passed";
                assertAction.Message = string.IsNullOrEmpty(message) ? "Value is not null" : message;
                assertAction.ConsoleOutput = $"✓ Assert Passed: Value of type {typeof(T).Name} is not null";
            }
            catch (AssertionException ex)
            {
                assertAction.Status = "Failed";
                assertAction.Message = ex.Message;
                assertAction.ConsoleOutput = $"✗ Assert Failed: Value is null\n{ex.Message}";
                assertAction.StackTrace = ex.StackTrace ?? string.Empty;
                throw;
            }
            finally
            {
                assertAction.DurationMs = (int)(DateTime.Now - assertAction.Timestamp).TotalMilliseconds;
                AssertLogger.LogAssert(assertAction);
            }
        }

        /// <summary>
        /// Assert that two collections are equal
        /// </summary>
        public static void AssertCollectionEqual<T>(this IApp app, IEnumerable<T> expected, IEnumerable<T> actual, string message = "", [CallerMemberName] string assertName = "")
        {
            var assertAction = new AssertAction
            {
                ActionName = $"AssertCollectionEqual: {assertName}",
                AssertType = "CollectionEqual",
                Timestamp = DateTime.Now
            };

            try
            {
                var expectedList = expected?.ToList() ?? new List<T>();
                var actualList = actual?.ToList() ?? new List<T>();
                
                ClassicAssert.AreEqual(expectedList.Count, actualList.Count, $"Collection counts don't match. {message}");
                
                for (int i = 0; i < expectedList.Count; i++)
                {
                    ClassicAssert.AreEqual(expectedList[i], actualList[i], $"Collections differ at index {i}. {message}");
                }
                
                assertAction.Status = "Passed";
                assertAction.Message = string.IsNullOrEmpty(message) ? $"Collections are equal ({expectedList.Count} items)" : message;
                assertAction.ConsoleOutput = $"✓ Assert Passed: Collections match with {expectedList.Count} items";
            }
            catch (AssertionException ex)
            {
                assertAction.Status = "Failed";
                assertAction.Message = ex.Message;
                assertAction.ConsoleOutput = $"✗ Assert Failed: Collections are not equal\n{ex.Message}";
                assertAction.StackTrace = ex.StackTrace ?? string.Empty;
                throw;
            }
            finally
            {
                assertAction.DurationMs = (int)(DateTime.Now - assertAction.Timestamp).TotalMilliseconds;
                AssertLogger.LogAssert(assertAction);
            }
        }

        /// <summary>
        /// Assert that a collection contains an item
        /// </summary>
        public static void AssertContains<T>(this IApp app, T item, IEnumerable<T> collection, string message = "", [CallerMemberName] string assertName = "")
        {
            var assertAction = new AssertAction
            {
                ActionName = $"AssertContains: {assertName}",
                AssertType = "Contains",
                Timestamp = DateTime.Now
            };

            try
            {
                var list = collection?.ToList() ?? new List<T>();
                ClassicAssert.IsTrue(list.Contains(item), string.IsNullOrEmpty(message) ? $"Collection does not contain item '{item}'" : message);
                
                assertAction.Status = "Passed";
                assertAction.Message = string.IsNullOrEmpty(message) ? $"Collection contains item '{item}'" : message;
                assertAction.ConsoleOutput = $"✓ Assert Passed: Collection contains '{item}'";
            }
            catch (AssertionException ex)
            {
                assertAction.Status = "Failed";
                assertAction.Message = ex.Message;
                assertAction.ConsoleOutput = $"✗ Assert Failed: Collection does not contain '{item}'\n{ex.Message}";
                assertAction.StackTrace = ex.StackTrace ?? string.Empty;
                throw;
            }
            finally
            {
                assertAction.DurationMs = (int)(DateTime.Now - assertAction.Timestamp).TotalMilliseconds;
                AssertLogger.LogAssert(assertAction);
            }
        }

        /// <summary>
        /// Assert that a value is greater than a threshold
        /// </summary>
        public static void AssertGreaterThan<T>(this IApp app, T value, T threshold, string message = "", [CallerMemberName] string assertName = "") where T : IComparable<T>
        {
            var assertAction = new AssertAction
            {
                ActionName = $"AssertGreaterThan: {assertName}",
                AssertType = "GreaterThan",
                Timestamp = DateTime.Now
            };

            try
            {
                var comparison = value.CompareTo(threshold);
                ClassicAssert.IsTrue(comparison > 0, string.IsNullOrEmpty(message) ? $"Expected {value} > {threshold}" : message);
                
                assertAction.Status = "Passed";
                assertAction.Message = string.IsNullOrEmpty(message) ? $"{value} is greater than {threshold}" : message;
                assertAction.ConsoleOutput = $"✓ Assert Passed: {value} > {threshold}";
            }
            catch (AssertionException ex)
            {
                assertAction.Status = "Failed";
                assertAction.Message = ex.Message;
                assertAction.ConsoleOutput = $"✗ Assert Failed: {value} is not greater than {threshold}\n{ex.Message}";
                assertAction.StackTrace = ex.StackTrace ?? string.Empty;
                throw;
            }
            finally
            {
                assertAction.DurationMs = (int)(DateTime.Now - assertAction.Timestamp).TotalMilliseconds;
                AssertLogger.LogAssert(assertAction);
            }
        }

        /// <summary>
        /// Custom assertion with a lambda condition
        /// </summary>
        public static void AssertCustom(this IApp app, Func<bool> condition, string failureMessage, string passMessage = "", [CallerMemberName] string assertName = "")
        {
            var assertAction = new AssertAction
            {
                ActionName = $"AssertCustom: {assertName}",
                AssertType = "Custom",
                Timestamp = DateTime.Now
            };

            try
            {
                bool result = condition();
                ClassicAssert.IsTrue(result, failureMessage);
                
                assertAction.Status = "Passed";
                assertAction.Message = string.IsNullOrEmpty(passMessage) ? "Custom assertion passed" : passMessage;
                assertAction.ConsoleOutput = $"✓ Assert Passed: {passMessage}";
            }
            catch (AssertionException ex)
            {
                assertAction.Status = "Failed";
                assertAction.Message = failureMessage;
                assertAction.ConsoleOutput = $"✗ Assert Failed: {failureMessage}\n{ex.Message}";
                assertAction.StackTrace = ex.StackTrace ?? string.Empty;
                throw;
            }
            finally
            {
                assertAction.DurationMs = (int)(DateTime.Now - assertAction.Timestamp).TotalMilliseconds;
                AssertLogger.LogAssert(assertAction);
            }
        }
    }
    
    internal static class StringExtensions
    {
        public static bool IsNullOrEmpty(this string str) => string.IsNullOrEmpty(str);
    }
}
