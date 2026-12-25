# 1151VR-HW8-413401522-陳馨宇


Youtube Link: https://youtu.be/ycdFWQ-XtT4 
Github Link: https://github.com/GxDoDoxG/1151VR-HW8-413401522.git



設計想法:
玩家踩著雲往上跳，碰到最上面的旗子就過關。攝影機的 Controller 會跟著玩家的 position 加上 offset 移動。重生、過關動畫和遊戲場景之間的轉換都是用 LoadScene，而不是直接移動角色的位置，這樣每次重來所有東西都會回到初始狀態。跳躍時用 Physics.IgnoreCollision() 忽略玩家和雲的碰撞，讓玩家可以從下面穿過雲朵再踩上去。

遇到困難:
站在雲上走動的時候，有時候會突然穿過去掉下去。原因是站著時腳的高度跟雲的 Collider 頂端幾乎一樣，只要有一點誤差，就會被判斷成在雲的下面而變成可以穿過。後來加了 Tolerance 這個值，讓判斷有一點容許範圍，就不會因為小誤差掉下去了。

遊戲說明:
用鍵盤左右鍵或 AD 鍵左右移動，按下或按住空白鍵可以跳躍。踩著雲一路往上跳，碰到最上面的旗子就勝利了。
