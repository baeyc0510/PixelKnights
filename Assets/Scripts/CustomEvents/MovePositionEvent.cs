/*
 * Class: MovePositionEvent
 * Author: Yuchan Bae
 * Created: 2024년 8월 18일 일요일
 * Description: (Write DESCRIPTION)
 */

using System.Numerics;

namespace CustomEvents
{
    public class MovePositionEvent : CustomEvent
    {
        public int StageId;
        public Vector3 TargetPosition;
    }
}