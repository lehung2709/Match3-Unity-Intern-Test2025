using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="PosRecord",menuName ="PosRecord")]
public class PosRecord : ScriptableObject
{
    public List<Vector2> winPosList;
    public List<Vector2> losePosList;

}
