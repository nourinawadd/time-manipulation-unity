using UnityEngine;
public interface ITimeRewindable
{
    void RecordSnapshot();
    void Rewind();
    void FastForward();
    void OnTimeStateChanged(TimeManager.TimeState newState);
}