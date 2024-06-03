/*
 * Class: StageBase
 * Author: Yuchan Bae
 * Created: 2024년 4월 30일 화요일
 * Description: (Write DESCRIPTION)
 */

using UnityEngine;

namespace Stages
{
    public class StageBase : SceneObject
    {
        public Collider2D CameraConfinerShape;
        public int StageId { get; protected set; }= -1;
    }
}