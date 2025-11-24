using Common.Config;
using Common.Utilities;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace Common.Database
{
    class DbConnection
    {
        public static bool GenerateDatabase()
        {
            MySqlCommand command = new MySqlCommand();
            MySqlConnection connection = null;
            try
            {
                command.CommandText = $"CREATE DATABASE {DatabaseConfig.Instance.DbName};";
                connection = DbFactory.Instance.ConnectionNonDb;
                command.Connection = connection;
                connection.Open();
                command.ExecuteNonQuery();
            }
            catch (MySqlException e)
            {
                Console.WriteLine(e);
                return false;
            }
            finally
            {
                if (connection != null) connection.Close();
                if (command != null) command.Dispose();
            }
            return true;
        }
        public static MySqlErrorCode Select(MySqlCommand command, Action<MySqlDataReader> result, string errMsg = "")
        {
            MySqlConnection connection = null;
            try
            {
                connection = DbFactory.Instance.Connection;
                command.Connection = connection;
                connection.Open();
                result?.Invoke(command.ExecuteReader());
            }
            catch (MySqlException e)
            {
                Log.Error($"{errMsg} : {e}");
                if (e.InnerException?.Message.Contains("Unknown database ") ?? false) return MySqlErrorCode.DatabaseNameError;
                return (MySqlErrorCode)e.Number;
            }
            finally
            {
                if (connection != null) connection.Close();
                if (command != null) command.Dispose();
            }
            return 0;
        }
        public static MySqlErrorCode Select(string query, Action<MySqlDataReader> result, Action<MySqlCommand> setParameters = null, string errMsg = "")
        {
            MySqlConnection connection = null;
            MySqlCommand command = null;
            try
            {
                connection = DbFactory.Instance.Connection;
                command = connection.CreateCommand();
                command.CommandText = query;
                setParameters?.Invoke(command);
                connection.Open();
                result?.Invoke(command.ExecuteReader());
            }
            catch (MySqlException e)
            {
                Log.Error($"{errMsg} : {e}");
                if (e.InnerException?.Message.Contains("Unknown database ") ?? false) return MySqlErrorCode.DatabaseNameError;
                return (MySqlErrorCode)e.Number;
            }
            finally
            {
                if (connection != null) connection.Close();
                if (command != null) command.Dispose();
            }
            return 0;
        }
        public static MySqlErrorCode InsertUpdate(string query, string errMsg = "")
        {
            MySqlConnection connection = null;
            MySqlCommand command = null;
            try
            {
                connection = DbFactory.Instance.Connection;
                command = connection.CreateCommand();
                command.CommandText = query;
                connection.Open();
                command.ExecuteNonQuery();
            }
            catch (MySqlException e)
            {
                Log.Error($"{errMsg} : {e}");
                if (e.InnerException?.Message.Contains("Unknown database ") ?? false) return MySqlErrorCode.DatabaseNameError;
                return (MySqlErrorCode)e.Number;
            }
            finally
            {
                if (connection != null) connection.Close();
                if (command != null) command.Dispose();
            }
            return 0;
        }
        public static MySqlErrorCode InsertUpdate(string query, Action<MySqlCommand> handleInsertUpdate, string errMsg = "")
        {
            MySqlConnection connection = null;
            MySqlCommand command = null;
            try
            {
                connection = DbFactory.Instance.Connection;
                command = connection.CreateCommand();
                command.CommandText = query;
                handleInsertUpdate?.Invoke(command);
                connection.Open();
                command.ExecuteNonQuery();
            }
            catch (MySqlException e)
            {
                Log.Error($"{errMsg} : {e}");
                if (e.InnerException?.Message.Contains("Unknown database ") ?? false) return MySqlErrorCode.DatabaseNameError;
                return (MySqlErrorCode)e.Number;
            }
            finally
            {
                if (connection != null) connection.Close();
                if (command != null) command.Dispose();
            }
            return 0;
        }
        public static MySqlErrorCode InsertUpdate(MySqlCommand command, string errMsg = "")
        {
            MySqlConnection connection = null;
            try
            {
                connection = DbFactory.Instance.Connection;
                command.Connection = connection;
                connection.Open();
                command.ExecuteNonQuery();
            }
            catch (MySqlException e)
            {
                Log.Error($"{errMsg} : {e}");
                if (e.InnerException?.Message.Contains("Unknown database ") ?? false) return MySqlErrorCode.DatabaseNameError;
                return (MySqlErrorCode)e.Number;
            }
            finally
            {
                if (connection != null) connection.Close();
                if (command != null) command.Dispose();
            }
            return 0;
        }
        public static MySqlErrorCode InsertUpdates(string query, IEnumerable<MySqlParameterCollection> parameters, string errMsg = "")
        {
            MySqlConnection connection = null;
            MySqlCommand command = null;
            MySqlTransaction transaction = null;
            try
            {
                connection = DbFactory.Instance.Connection;
                connection.Open();
                transaction = connection.BeginTransaction();
                command = connection.CreateCommand();
                command.CommandText = query;
                foreach (var parameter in parameters)
                {
                    command.Parameters.Clear();
                    foreach (MySqlParameter param in parameter)
                    {
                        command.Parameters.Add(param);
                    }
                    command.ExecuteNonQuery();
                }
                transaction.Commit();
            }
            catch (MySqlException e)
            {
                Log.Error($"{errMsg} : {e}");
                transaction.Rollback();
                if (e.InnerException?.Message.Contains("Unknown database ") ?? false) return MySqlErrorCode.DatabaseNameError;
                return (MySqlErrorCode)e.Number;
            }
            finally
            {
                if (connection != null) connection.Close();
                if (transaction != null) transaction.Dispose();
                if (command != null) command.Dispose();
            }
            return 0;
        }
    }
}
