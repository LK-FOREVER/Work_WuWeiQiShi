// // ©2015 - 2023 Candy Smith
// // All rights reserved
// // Redistribution of this software is strictly not allowed.
// // Copy of this software can be obtained from unity asset store only.
// // THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// // IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// // FITNESS FOR A PARTICULAR PURPOSE AND NON-INFRINGEMENT. IN NO EVENT SHALL THE
// // AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// // LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// // OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
// // THE SOFTWARE.

using POPBlocks.Scripts.LevelHandle;
using POPBlocks.Scripts.Utils;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms;


namespace POPBlocks.Scripts.Items
{
    // 圈
    public class ChangeCricleItem : Item
    {
        public delegate void OnValueChange(GameObject obj);
        public static event OnValueChange ValueChangedCircle;

        public void OnTriggerEnter2D(Collider2D collision)
        {
            //主角碰到left
            if (collision.gameObject.tag == "Player"  )
            {
                if (ValueChangedCircle != null)
                {
                    ValueChangedCircle(collision.gameObject);
                }
            }
        }
    }
}