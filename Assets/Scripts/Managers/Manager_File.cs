/*
 * Class: Manager_File
 * Author: 최대원
 * Created: 2024년 4월 16일 화요일
 * Description: 파일 저장 불러오기를 관리하는 메니저
 */


using Newtonsoft.Json;
using System.IO;
using System.Text;
using UnityEngine;
using Directory = System.IO.Directory;
using File = System.IO.File;

public class Manager_File
{

    /// <summary>
    /// Json으로 직렬화하여 경로에 저장
    /// </summary>
    /// <typeparam name="T">타입</typeparam>
    /// <param name="path">저장 경로</param>
    /// <param name="fileName">파일 이름</param>
    /// <param name="obj">저장 할 오브젝트</param>
    public void SaveToJson<T>(string path, string fileName, T obj)
    {

        var fullPath = Path.Combine(path, $"{fileName}.json");

        if (!Directory.Exists(path))
        {

            Directory.CreateDirectory(path);

        }

        using(FileStream fs = File.Exists(fullPath) ? File.OpenWrite(fullPath) : File.Create(fullPath))
        {

            var text = JsonConvert.SerializeObject(obj, new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.Auto
            });

            fs.SetLength(0);
            fs.Write(Encoding.UTF8.GetBytes(text));
            fs.Close();

        }

    }

    /// <summary>
    /// 스트링이 적힌 파일을 생성 & 저장
    /// </summary>
    /// <param name="path"></param>
    /// <param name="fileName"></param>
    /// <param name="value"></param>
    public void Save(string path, string fileName, string value)
    {

        var fullPath = Path.Combine(path, $"{fileName}.json");

        if (!Directory.Exists(path))
        {

            Directory.CreateDirectory(path);

        }

        using (FileStream fs = File.Exists(fullPath) ? File.OpenWrite(fullPath) : File.Create(fullPath))
        {

            fs.SetLength(0);
            fs.Write(Encoding.UTF8.GetBytes(value));
            fs.Close();

        }

    }

    /// <summary>
    /// Json데이터를 읽어서 객체로 변환
    /// </summary>
    /// <typeparam name="T">타입</typeparam>
    /// <param name="path">경로</param>
    /// <param name="fileName">파일 이름</param>
    /// <returns>생성된 T형식 객체</returns>
    public T FileLoadToJson<T>(string path, string fileName)
    {

        var fullPath = Path.Combine(path, $"{fileName}.json");

        if (!Directory.Exists(path) || !File.Exists(fullPath)) return default(T);

        using(FileStream fs = File.OpenRead(fullPath))
        {

            byte[] bytes = new byte[fs.Length];

            fs.Read(bytes, 0, bytes.Length);

            var text = Encoding.UTF8.GetString(bytes);
            fs.Close();

            return JsonConvert.DeserializeObject<T>(text, new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.Auto
            });

        }

    }

    /// <summary>
    /// Json데이터를 읽어서 반환
    /// </summary>
    /// <param name="path">경로</param>
    /// <param name="fileName">파일 이름</param>
    public string FileLoad(string path, string fileName)
    {

        var fullPath = Path.Combine(path, $"{fileName}.json");

        if (!Directory.Exists(path) || !File.Exists(fullPath)) return string.Empty;

        using (FileStream fs = File.OpenRead(fullPath))
        {

            byte[] bytes = new byte[fs.Length];

            fs.Read(bytes, 0, bytes.Length);

            var text = Encoding.UTF8.GetString(bytes);
            fs.Close();

            return text;

        }

    }

}
