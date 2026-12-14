
/* FUNCTION 1407705e0 FUN_1407705e0 */

void FUN_1407705e0(undefined8 param_1)

{
  int iVar1;
  longlong *plVar2;
  longlong lVar3;
  undefined8 uVar4;
  
  plVar2 = (longlong *)func_0x0001403a2ed0();
  lVar3 = (**(code **)(*plVar2 + 0x180))(plVar2);
  if (lVar3 != 0) {
    iVar1 = *(int *)(lVar3 + 8);
    lVar3 = func_0x0001403a2ed0(param_1);
    if (iVar1 == *(int *)(lVar3 + 0x948)) {
      plVar2 = (longlong *)func_0x0001403a2ea0();
      lVar3 = *plVar2;
      uVar4 = func_0x00014115c5c0(param_1,0xeb);
      (**(code **)(lVar3 + 0xa0))(plVar2,0x1414292b0,uVar4,1,0xa0ffffff,0,0);
      return;
    }
    func_0x0001403a2e80(param_1);
    func_0x000140cfe690();
  }
  return;
}



/* FUNCTION 140cfe430 FUN_140cfe430 */

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_140cfe430(undefined4 param_1)

{
  undefined2 *puVar1;
  
  puVar1 = (undefined2 *)func_0x000140f74a60(6);
  if (puVar1 != (undefined2 *)0x0) {
    *puVar1 = 0x48;
    *(undefined4 *)(puVar1 + 1) = param_1;
    FUN_140e0d010(*(undefined8 *)(_DAT_141becd78 + 0x40),puVar1,6);
    func_0x000140f74a50(puVar1);
  }
  return;
}



/* FUNCTION 140cfe5c0 FUN_140cfe5c0 */

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_140cfe5c0(undefined4 param_1)

{
  undefined4 uVar1;
  undefined2 *puVar2;
  
  puVar2 = (undefined2 *)func_0x000140f74a60(6);
  if (puVar2 != (undefined2 *)0x0) {
    *puVar2 = 0x1b;
    *(undefined4 *)(puVar2 + 1) = param_1;
    FUN_140e0d010(*(undefined8 *)(_DAT_141becd78 + 0x40),puVar2,6);
    uVar1 = func_0x000140b55980();
    func_0x000140f76690(1,0x1415b64a8,uVar1,param_1);
    func_0x000140f74a50(puVar2);
  }
  return;
}



/* FUNCTION 140cfe630 FUN_140cfe630 */

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_140cfe630(undefined4 param_1)

{
  undefined2 *puVar1;
  
  puVar1 = (undefined2 *)func_0x000140f74a60(6);
  if (puVar1 != (undefined2 *)0x0) {
    *puVar1 = 0x1f;
    *(undefined4 *)(puVar1 + 1) = param_1;
    FUN_140e0d010(*(undefined8 *)(_DAT_141becd78 + 0x40),puVar1,6);
    func_0x000140f74a50(puVar1);
  }
  return;
}



/* FUNCTION 140e0d010 FUN_140e0d010 */

undefined FUN_140e0d010(longlong param_1,undefined8 param_2,int param_3,undefined8 param_4)

{
  ulonglong uVar1;
  undefined2 *puVar2;
  undefined uVar3;
  undefined2 uVar4;
  undefined8 uVar5;
  longlong lVar6;
  undefined8 uVar7;
  undefined8 uStack_40;
  undefined4 uStack_38;
  undefined8 uStack_30;
  undefined auStack_28 [16];
  longlong lStack_18;
  
  uVar7 = 0xfffffffffffffffe;
  uStack_40 = 0x1415d19d0;
  uStack_30 = 0x141404ad8;
  lStack_18 = 0;
  uStack_38 = 0x22;
  lVar6 = (longlong)param_3;
  if (param_3 == 0) {
    auStack_28._0_8_ = 0;
    uVar5 = auStack_28._0_8_;
    auStack_28 = ZEXT816(0);
  }
  else {
    lStack_18 = 2;
    uVar1 = lVar6 - 1;
    while (uVar1 = uVar1 >> 1, uVar1 != 0) {
      lStack_18 = lStack_18 * 2;
    }
    auStack_28 = ZEXT816(0);
    auStack_28._8_8_ = realloc(0);
    auStack_28._0_8_ = auStack_28._8_8_;
    uVar5 = auStack_28._8_8_;
  }
  memmove(uVar5,param_2,lVar6,param_4,uVar7);
  puVar2 = (undefined2 *)auStack_28._0_8_;
  auStack_28._8_8_ = auStack_28._0_8_ + lVar6;
  if (*(char *)(param_1 + 0x4e0) != '\0') {
    uVar4 = func_0x000140df6140(*(undefined2 *)auStack_28._0_8_);
    *puVar2 = uVar4;
  }
  uVar3 = func_0x000140e0d1c0(param_1,&uStack_40,0);
  uStack_30 = 0x141404ad8;
  free(auStack_28._0_8_);
  return uVar3;
}


