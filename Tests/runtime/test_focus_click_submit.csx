#load "../fixtures/focus.csx"
using UnityEngine;

await Focus.Open();
await Focus.Click();
await Focus.Press(KeyCode.Return);
Focus.Seen("key:submit");
Focus.StillOpen();
Focus.Close();
