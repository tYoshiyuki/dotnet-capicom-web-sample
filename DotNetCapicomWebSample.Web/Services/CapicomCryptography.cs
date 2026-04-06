using System;
using System.Runtime.InteropServices;
using CAPICOM;

namespace DotNetCapicomWebSample.Web.Services
{
    public static class CapicomCryptography
    {
        public static bool IsAvailable()
        {
            EncryptedData encryptedData = null;

            try
            {
                encryptedData = CreateEncryptedData();
                return true;
            }
            catch (COMException)
            {
                return false;
            }
            catch (InvalidOperationException)
            {
                return false;
            }
            finally
            {
                ReleaseComObject(encryptedData);
            }
        }

        public static string Encrypt(string plainText, string keyString)
        {
            if (plainText == null) throw new ArgumentNullException(nameof(plainText));
            if (keyString == null) throw new ArgumentNullException(nameof(keyString));

            EncryptedData encryptedData = null;

            try
            {
                encryptedData = CreateConfiguredEncryptedData(keyString);
                encryptedData.Content = plainText;

                return encryptedData.Encrypt();
            }
            finally
            {
                ReleaseComObject(encryptedData);
            }
        }

        public static string Decrypt(string cipherTextBase64, string keyString)
        {
            if (cipherTextBase64 == null) throw new ArgumentNullException(nameof(cipherTextBase64));
            if (keyString == null) throw new ArgumentNullException(nameof(keyString));

            EncryptedData encryptedData = null;

            try
            {
                encryptedData = CreateConfiguredEncryptedData(keyString);
                encryptedData.Decrypt(cipherTextBase64);

                return encryptedData.Content;
            }
            finally
            {
                ReleaseComObject(encryptedData);
            }
        }

        private static EncryptedData CreateEncryptedData()
        {
            return (EncryptedData)new EncryptedDataClass();
        }

        private static EncryptedData CreateConfiguredEncryptedData(string keyString)
        {
            EncryptedData encryptedData = CreateEncryptedData();
            encryptedData.Algorithm.Name = CAPICOM_ENCRYPTION_ALGORITHM.CAPICOM_ENCRYPTION_ALGORITHM_3DES;
            encryptedData.SetSecret(keyString, CAPICOM_SECRET_TYPE.CAPICOM_SECRET_PASSWORD);
            return encryptedData;
        }

        private static void ReleaseComObject(object comObject)
        {
            if (comObject != null && Marshal.IsComObject(comObject))
            {
                Marshal.FinalReleaseComObject(comObject);
            }
        }
    }
}