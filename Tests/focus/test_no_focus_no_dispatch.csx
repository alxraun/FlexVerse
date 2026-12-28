#load "../fixtures/focus.csx"
using UnityEngine;

await Focus.Open();
await Focus.Press(KeyCode.Return);
Focus.NotSeen("key:submit");
Focus.StillOpen();
Focus.Close();
