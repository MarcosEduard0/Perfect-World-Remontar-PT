
/* FUNCTION 14076ff00 FUN_14076ff00 */

void FUN_14076ff00(undefined8 param_1)

{
  undefined4 uVar1;
  undefined8 uVar2;
  undefined auStackX_18 [16];
  
  uVar2 = func_0x000140f74ec0(auStackX_18,&DAT_141684640);
  uVar1 = func_0x00014115bb60(param_1,uVar2);
  func_0x0001403a2e80(param_1);
  func_0x000140cfe3d0(uVar1);
  return;
}



/* FUNCTION 14076ff50 FUN_14076ff50 */

void FUN_14076ff50(undefined8 param_1)

{
  undefined8 uVar1;
  undefined8 uVar2;
  undefined auStackX_18 [16];
  
  uVar1 = func_0x000140f74ec0(auStackX_18,&DAT_141684640);
  uVar1 = func_0x00014115bb60(param_1,uVar1);
  uVar2 = func_0x0001403a2e60(param_1);
  func_0x00014096b8a0(uVar2,0xee,1,0,uVar1,0,0,0,0);
  return;
}



/* FUNCTION 14076ffc0 FUN_14076ffc0 */

void FUN_14076ffc0(undefined8 param_1)

{
  char cVar1;
  longlong *plVar2;
  longlong lVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  undefined8 uStackX_18;
  undefined8 *puStackX_20;
  
  plVar2 = (longlong *)func_0x0001403a2ed0();
  lVar3 = (**(code **)(*plVar2 + 0x180))(plVar2);
  if (lVar3 != 0) {
    cVar1 = func_0x000140d68090();
    if (cVar1 == '\0') {
      func_0x0001407705e0(param_1);
    }
    else {
      puStackX_20 = (undefined8 *)func_0x000140f744d0(0x10);
      if (puStackX_20 == (undefined8 *)0x0) {
        puVar5 = (undefined8 *)0x0;
      }
      else {
        *puStackX_20 = 0x1414e5d38;
        puStackX_20[1] = param_1;
        puVar5 = puStackX_20;
      }
      uVar4 = func_0x0001403a2ea0(param_1);
      uVar4 = func_0x0001411674d0(uVar4,0x475a);
      func_0x000140f77400(&uStackX_18,uVar4);
      uVar4 = func_0x0001403a2ea0(param_1);
      func_0x0001409880b0(uVar4,&DAT_141684640,uStackX_18,4,0xa0ffffff,0,puVar5,0);
      func_0x000140f77530(&uStackX_18);
    }
  }
  return;
}



/* FUNCTION 1407700c0 FUN_1407700c0 */

void FUN_1407700c0(undefined8 param_1)

{
  undefined8 uVar1;
  char cVar2;
  undefined4 uVar3;
  undefined8 *puVar4;
  undefined8 uStackX_18;
  undefined auStackX_20 [8];
  
  cVar2 = func_0x000140d68090();
  if (cVar2 == '\0') {
    uVar1 = func_0x000140f74ec0(&uStackX_18,&DAT_141684640);
    uVar3 = func_0x00014115bb60(param_1,uVar1);
    func_0x0001403a2e80(param_1);
    func_0x000140cfe630(uVar3);
  }
  else {
    puVar4 = (undefined8 *)func_0x000140f744d0(0x10);
    if (puVar4 == (undefined8 *)0x0) {
      puVar4 = (undefined8 *)0x0;
    }
    else {
      uVar1 = func_0x000140f74ec0(auStackX_20,&DAT_141684640);
      uVar3 = func_0x00014115bb60(param_1,uVar1);
      *puVar4 = 0x1414e5d68;
      *(undefined4 *)(puVar4 + 1) = uVar3;
    }
    uVar1 = func_0x0001403a2ea0(param_1);
    uVar1 = func_0x0001411674d0(uVar1,0x475a);
    func_0x000140f77400(&uStackX_18,uVar1);
    uVar1 = func_0x0001403a2ea0(param_1);
    func_0x0001409880b0(uVar1,&DAT_141684640,uStackX_18,4,0xa0ffffff,0,puVar4,0);
    func_0x000140f77530(&uStackX_18);
  }
  return;
}



/* FUNCTION 1407701f0 FUN_1407701f0 */

void FUN_1407701f0(undefined8 param_1)

{
  undefined8 uVar1;
  char cVar2;
  undefined4 uVar3;
  undefined8 *puVar4;
  undefined8 uStackX_18;
  undefined auStackX_20 [8];
  
  cVar2 = func_0x000140d68090();
  if (cVar2 == '\0') {
    uVar1 = func_0x000140f74ec0(&uStackX_18,&DAT_141684640);
    uVar3 = func_0x00014115bb60(param_1,uVar1);
    func_0x0001403a2e80(param_1);
    func_0x000140cfe430(uVar3);
  }
  else {
    puVar4 = (undefined8 *)func_0x000140f744d0(0x10);
    if (puVar4 == (undefined8 *)0x0) {
      puVar4 = (undefined8 *)0x0;
    }
    else {
      uVar1 = func_0x000140f74ec0(auStackX_20,&DAT_141684640);
      uVar3 = func_0x00014115bb60(param_1,uVar1);
      *puVar4 = 0x1414e5d50;
      *(undefined4 *)(puVar4 + 1) = uVar3;
    }
    uVar1 = func_0x0001403a2ea0(param_1);
    uVar1 = func_0x0001411674d0(uVar1,0x475a);
    func_0x000140f77400(&uStackX_18,uVar1);
    uVar1 = func_0x0001403a2ea0(param_1);
    func_0x0001409880b0(uVar1,&DAT_141684640,uStackX_18,4,0xa0ffffff,0,puVar4,0);
    func_0x000140f77530(&uStackX_18);
  }
  return;
}



/* FUNCTION 140770320 FUN_140770320 */

void FUN_140770320(undefined8 param_1)

{
  undefined8 uVar1;
  longlong lVar2;
  
  uVar1 = func_0x0001403a2ea0();
  func_0x0001409a0a00(uVar1,1);
  lVar2 = func_0x0001403a2ea0(param_1);
                    /* WARNING: Could not recover jumptable at 0x000140770359. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(**(longlong **)(lVar2 + 0x5a8) + 0x48))(*(longlong **)(lVar2 + 0x5a8),1,0);
  return;
}



/* FUNCTION 140770360 FUN_140770360 */

void FUN_140770360(undefined8 param_1)

{
  undefined4 uVar1;
  undefined8 uVar2;
  undefined auStackX_18 [16];
  
  uVar2 = func_0x000140f74ec0(auStackX_18,&DAT_141684640);
  uVar1 = func_0x00014115bb60(param_1,uVar2);
  uVar2 = func_0x0001403a2ed0(param_1);
  func_0x000140ad7dd0(uVar2,uVar1,0);
  return;
}



/* FUNCTION 1407703b0 FUN_1407703b0 */

void FUN_1407703b0(undefined8 param_1)

{
  char cVar1;
  undefined4 uVar2;
  longlong *plVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  undefined auStackX_18 [16];
  
  cVar1 = func_0x000140b55fa0(0,8);
  if (cVar1 != '\0') {
    return;
  }
  plVar3 = (longlong *)func_0x0001403a2ea0(param_1);
  plVar3 = (longlong *)(**(code **)(*plVar3 + 0x78))(plVar3,0x1414b8a68);
  cVar1 = (**(code **)(*plVar3 + 0x80))(plVar3);
  if (cVar1 == '\0') {
    plVar3 = (longlong *)func_0x0001403a2ea0(param_1);
    plVar3 = (longlong *)(**(code **)(*plVar3 + 0x78))(plVar3,0x1414b8a78);
    cVar1 = (**(code **)(*plVar3 + 0x80))(plVar3);
    if (cVar1 == '\0') {
      uVar4 = func_0x000140f74ec0(auStackX_18,&DAT_141684640);
      uVar2 = func_0x00014115bb60(param_1,uVar4);
      uVar4 = func_0x0001403a2e80(param_1);
      cVar1 = func_0x000140e3fa80(uVar4,uVar2);
      if (cVar1 == '\0') {
        return;
      }
      uVar4 = func_0x00014115c5c0(param_1,0xd4);
      uVar5 = func_0x0001403a2ea0(param_1);
      uVar6 = 10;
      goto LAB_1407704b0;
    }
    uVar4 = func_0x0001403a2ea0(param_1);
    uVar4 = func_0x0001411674d0(uVar4,0x574a);
  }
  else {
    uVar4 = func_0x00014115c5c0(param_1,0x30f2);
  }
  uVar5 = func_0x0001403a2ea0(param_1);
  uVar6 = 8;
LAB_1407704b0:
  func_0x000140978830(uVar5,uVar4,uVar6,0xffffffff,0,0,0,0,0,0);
  return;
}



/* FUNCTION 1407704f0 FUN_1407704f0 */

void FUN_1407704f0(undefined8 param_1)

{
  undefined4 uVar1;
  longlong *plVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  longlong lVar5;
  undefined8 uStackX_18;
  undefined auStackX_20 [8];
  undefined auStack_18 [8];
  undefined8 uStack_10;
  
  uVar3 = func_0x000140f74ec0(&uStackX_18,&DAT_141684640);
  uVar1 = func_0x00014115bb60(param_1,uVar3);
  uVar3 = func_0x0001403a2e60(param_1);
  uVar4 = func_0x0001409690d0(uVar3,uVar1,1);
  lVar5 = func_0x0001403a2ea0(param_1);
  uVar3 = *(undefined8 *)(lVar5 + 0x628);
  uStack_10 = 0xfffffffffffffffe;
  plVar2 = (longlong *)func_0x00014115bd20(uVar3,0x141437070);
  uVar4 = func_0x000140f77400(auStack_18,uVar4);
  uVar4 = func_0x0001402de410(auStackX_20,0x14168be64,uVar4);
  func_0x00014013dc60(&uStackX_18,uVar4,0x141409e2c);
  func_0x000140f77530(auStackX_20);
  func_0x000140f77530(auStack_18);
  (**(code **)(*plVar2 + 0x88))(plVar2,uStackX_18);
  func_0x0001403deed0(uVar3,4);
  uVar4 = func_0x0001403a2ea0(uVar3);
  func_0x0001411667f0(uVar4,uVar3);
  func_0x000141159950(uVar3,plVar2);
  func_0x000140f77530(&uStackX_18);
  return;
}



/* FUNCTION 140d4eff0 FUN_140d4eff0 */

undefined8 * FUN_140d4eff0(undefined8 *param_1,undefined8 param_2,undefined4 param_3)

{
  *param_1 = 0x1415bd820;
  *(undefined4 *)((longlong)param_1 + 0x4c) = 0x4b095440;
  *(undefined4 *)(param_1 + 10) = 0x4b095440;
  *(undefined4 *)((longlong)param_1 + 0x54) = 0x4b095440;
  func_0x000140380eb0(param_1 + 0xe);
  param_1[2] = param_2;
  *(undefined4 *)((longlong)param_1 + 0x1c) = 0;
  param_1[5] = 0;
  *(undefined4 *)(param_1 + 6) = 0;
  param_1[7] = 0;
  *(undefined4 *)(param_1 + 8) = 0;
  *(undefined *)((longlong)param_1 + 0x44) = 0;
  *(undefined4 *)(param_1 + 9) = 0;
  *(undefined *)(param_1 + 0xb) = 0;
  *(undefined4 *)((longlong)param_1 + 0x6c) = 0;
  *(undefined8 *)((longlong)param_1 + 0x5c) = 0;
  *(undefined4 *)(param_1 + 0x12) = 0xffffffff;
  *(undefined *)(param_1 + 1) = 0;
  *(undefined4 *)(param_1 + 3) = param_3;
  *(undefined4 *)(param_1 + 0xd) = 0xffffffff;
  return param_1;
}



/* FUNCTION 140d4f2a0 FUN_140d4f2a0 */

void FUN_140d4f2a0(longlong param_1,ulonglong param_2)

{
  longlong lVar1;
  
  lVar1 = func_0x000140d4f430(param_1,param_2,0);
  if (lVar1 == 0) {
    lVar1 = func_0x000140f744d0(0x98);
    if (lVar1 != 0) {
      lVar1 = FUN_140d4eff0(lVar1,param_1,param_2 & 0xffffffff);
      if (lVar1 != 0) {
        func_0x0001400cf2e0(param_1 + 0x18,lVar1);
      }
    }
  }
  return;
}


