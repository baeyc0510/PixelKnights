/*
 * Class: FileUtil
 * Author: Yuchan Bae
 * Created: 2024년 8월 25일 일요일
 * Description: (Write DESCRIPTION)
 */

using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Utils
{
    public static class FileUtils
    {
        /// 지정된 파일 경로에 대한 디렉터리를 확인하고, 없으면 생성
        private static void EnsureDirectoryExists(string filePath, bool shouldLog = false)
        {
            string directoryPath = Path.GetDirectoryName(filePath);

            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
                if (shouldLog)
                {
                    Debug.Log($"Directory created at {directoryPath}");
                }
            }
        }

        /// <summary>
        /// 파일의 내용을 읽어서 문자열 배열로 반환
        /// </summary>
        public static string[] ReadAllLines(string filePath, bool shouldLog = false)
        {
            // 디렉터리 확인 및 생성
            EnsureDirectoryExists(filePath, shouldLog);

            // 파일이 존재하면 내용을 읽어서 반환
            if (File.Exists(filePath))
            {
                if (shouldLog)
                {
                    Debug.Log($"Reading file at {filePath}");
                }
                return File.ReadAllLines(filePath);
            }
            else
            {
                if (shouldLog)
                {
                    Debug.LogWarning($"File not found at {filePath}. Returning empty array.");
                }
                return new string[0];  // 파일이 없으면 빈 배열 반환
            }
        }

        /// <summary>
        /// 파일에 문자열 배열을 씀
        /// </summary>
        public static void WriteAllLines(string filePath, string[] contents, bool shouldLog = false)
        {
            // 디렉터리 확인 및 생성
            EnsureDirectoryExists(filePath, shouldLog);

            // 파일에 내용을 씀
            File.WriteAllLines(filePath, contents);
            if (shouldLog)
            {
                Debug.Log($"File written successfully at {filePath}");
            }
        }

        /// <summary>
        /// 파일에 문자열 리스트를 씀
        /// </summary>
        public static void WriteAllLines(string filePath, List<string> contents, bool shouldLog = false)
        {
            WriteAllLines(filePath, contents.ToArray(), shouldLog);
        }

        /// <summary>
        /// 파일이 존재하는지 확인하고 없으면 생성
        /// </summary>
        public static void CreateFileIfNotExists(string filePath, bool shouldLog = false)
        {
            // 디렉터리 확인 및 생성
            EnsureDirectoryExists(filePath, shouldLog);

            // 파일이 존재하지 않으면 생성
            if (!File.Exists(filePath))
            {
                File.Create(filePath).Close();
                if (shouldLog)
                {
                    Debug.Log($"File created at {filePath}");
                }
            }
        }
        
        /// <summary>
        /// 파일에 단일 텍스트 문자열을 씀
        /// </summary>
        public static void WriteAllText(string filePath, string content, bool shouldLog = false)
        {
            // 디렉터리 확인 및 생성
            EnsureDirectoryExists(filePath, shouldLog);

            // 파일에 내용을 씀
            File.WriteAllText(filePath, content);
            if (shouldLog)
            {
                Debug.Log($"File written successfully at {filePath}");
            }
        }
    }

}